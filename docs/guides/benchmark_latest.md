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

| Method                         | PairCount | Mean             | Error            | StdDev          | Ratio    | RatioSD | Gen0     | Gen1     | Gen2     | Allocated | Alloc Ratio |
|------------------------------- |---------- |-----------------:|-----------------:|----------------:|---------:|--------:|---------:|---------:|---------:|----------:|------------:|
| **Lodestar_Pearson**               | **100**       |         **590.2 ns** |        **119.27 ns** |         **6.54 ns** |     **1.00** |    **0.01** |        **-** |        **-** |        **-** |         **-** |          **NA** |
| MetaNumerics_Pearson           | 100       |         539.9 ns |         54.40 ns |         2.98 ns |     0.91 |    0.01 |   0.0095 |        - |        - |     168 B |          NA |
| Lodestar_Spearman              | 100       |       1,419.8 ns |        199.59 ns |        10.94 ns |     2.41 |    0.03 |   0.2460 |        - |        - |    4144 B |          NA |
| MetaNumerics_Spearman          | 100       |       1,851.0 ns |        286.66 ns |        15.71 ns |     3.14 |    0.04 |   0.1202 |        - |        - |    2024 B |          NA |
| Lodestar_KendallTau            | 100       |       2,822.2 ns |        641.07 ns |        35.14 ns |     4.78 |    0.07 |        - |        - |        - |         - |          NA |
| MetaNumerics_KendallTau        | 100       |       5,426.2 ns |        505.42 ns |        27.70 ns |     9.19 |    0.10 |   0.0076 |        - |        - |     152 B |          NA |
| Lodestar_KendallTau_Asymptotic | 100       |       2,734.8 ns |        840.17 ns |        46.05 ns |     4.63 |    0.08 |        - |        - |        - |         - |          NA |
|                                |           |                  |                  |                 |          |         |          |          |          |           |             |
| **Lodestar_Pearson**               | **10000**     |      **53,232.4 ns** |      **5,597.74 ns** |       **306.83 ns** |     **1.00** |    **0.01** |        **-** |        **-** |        **-** |         **-** |          **NA** |
| MetaNumerics_Pearson           | 10000     |      41,342.3 ns |     16,269.01 ns |       891.76 ns |     0.78 |    0.02 |        - |        - |        - |     168 B |          NA |
| Lodestar_Spearman              | 10000     |     512,258.1 ns |    106,441.12 ns |     5,834.40 ns |     9.62 |    0.11 | 166.0156 | 166.0156 | 166.0156 | 1324848 B |          NA |
| MetaNumerics_Spearman          | 10000     |   1,274,614.8 ns |    255,279.25 ns |    13,992.72 ns |    23.94 |    0.26 |   7.8125 |        - |        - |  160427 B |          NA |
| Lodestar_KendallTau            | 10000     |   1,669,913.9 ns |    742,968.34 ns |    40,724.60 ns |    31.37 |    0.68 |        - |        - |        - |         - |          NA |
| MetaNumerics_KendallTau        | 10000     | 179,466,009.2 ns | 26,060,234.22 ns | 1,428,449.38 ns | 3,371.44 |   28.70 |        - |        - |        - |         - |          NA |
| Lodestar_KendallTau_Asymptotic | 10000     |   1,647,514.9 ns |    300,817.71 ns |    16,488.83 ns |    30.95 |    0.31 |        - |        - |        - |         - |          NA |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.DistributionIncumbentBenchmarks-report-github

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

| Method                          | Mean        | Error        | StdDev    | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|-------------------------------- |------------:|-------------:|----------:|------:|--------:|-------:|----------:|------------:|
| Lodestar_StudentCdf             | 1,260.25 ns |   122.679 ns |  6.724 ns | 1.000 |    0.01 |      - |         - |          NA |
| MathNet_StudentCdf              |   185.75 ns |     8.133 ns |  0.446 ns | 0.147 |    0.00 |      - |         - |          NA |
| MetaNumerics_StudentCdf         |   212.29 ns |    10.998 ns |  0.603 ns | 0.168 |    0.00 |      - |         - |          NA |
| Lodestar_StudentQuantile        | 3,953.22 ns |   464.095 ns | 25.439 ns | 3.137 |    0.02 |      - |         - |          NA |
| MathNet_StudentQuantile         | 3,377.50 ns | 1,462.516 ns | 80.165 ns | 2.680 |    0.06 | 0.0038 |     112 B |          NA |
| MetaNumerics_StudentQuantile    |   784.53 ns |   101.194 ns |  5.547 ns | 0.623 |    0.00 | 0.0172 |     288 B |          NA |
| Lodestar_FisherCdf              |   437.55 ns |   111.940 ns |  6.136 ns | 0.347 |    0.00 |      - |         - |          NA |
| MathNet_FisherCdf               |    73.21 ns |    11.856 ns |  0.650 ns | 0.058 |    0.00 |      - |         - |          NA |
| MetaNumerics_FisherCdf          |    79.79 ns |    37.146 ns |  2.036 ns | 0.063 |    0.00 |      - |         - |          NA |
| Lodestar_FisherQuantile         | 1,597.26 ns |   278.539 ns | 15.268 ns | 1.267 |    0.01 |      - |         - |          NA |
| MathNet_FisherQuantile          | 1,443.26 ns |   207.943 ns | 11.398 ns | 1.145 |    0.01 | 0.0057 |     104 B |          NA |
| MetaNumerics_FisherQuantile     |   203.84 ns |    11.962 ns |  0.656 ns | 0.162 |    0.00 |      - |         - |          NA |
| Lodestar_ChiSquaredCdf          |    20.06 ns |     1.846 ns |  0.101 ns | 0.016 |    0.00 |      - |         - |          NA |
| MathNet_ChiSquaredCdf           |    30.53 ns |     2.584 ns |  0.142 ns | 0.024 |    0.00 |      - |         - |          NA |
| MetaNumerics_ChiSquaredCdf      |    40.68 ns |     5.043 ns |  0.276 ns | 0.032 |    0.00 |      - |         - |          NA |
| Lodestar_ChiSquaredQuantile     |   243.22 ns |    27.065 ns |  1.484 ns | 0.193 |    0.00 |      - |         - |          NA |
| MathNet_ChiSquaredQuantile      |   290.67 ns |    35.382 ns |  1.939 ns | 0.231 |    0.00 |      - |         - |          NA |
| MetaNumerics_ChiSquaredQuantile |   235.92 ns |    34.808 ns |  1.908 ns | 0.187 |    0.00 |      - |         - |          NA |
| Lodestar_NormalCdf              |    11.62 ns |     1.759 ns |  0.096 ns | 0.009 |    0.00 |      - |         - |          NA |
| MathNet_NormalCdf               |    10.94 ns |     2.691 ns |  0.147 ns | 0.009 |    0.00 |      - |         - |          NA |
| MetaNumerics_NormalCdf          |    43.96 ns |    14.304 ns |  0.784 ns | 0.035 |    0.00 |      - |         - |          NA |
| Lodestar_NormalQuantile         |    15.98 ns |     1.229 ns |  0.067 ns | 0.013 |    0.00 |      - |         - |          NA |
| MathNet_NormalQuantile          |    15.52 ns |     3.438 ns |  0.188 ns | 0.012 |    0.00 |      - |         - |          NA |
| MetaNumerics_NormalQuantile     |   108.61 ns |    16.018 ns |  0.878 ns | 0.086 |    0.00 |      - |         - |          NA |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.DistributionTailBenchmarks-report-github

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

| Method                     | Mean       | Error       | StdDev    | Ratio | RatioSD | Allocated | Alloc Ratio |
|--------------------------- |-----------:|------------:|----------:|------:|--------:|----------:|------------:|
| ChiSquaredSfOneDf          |  17.065 ns |   2.5786 ns | 0.1413 ns |  1.00 |    0.01 |         - |          NA |
| ChiSquaredSfFourDf         |   6.715 ns |   0.4068 ns | 0.0223 ns |  0.39 |    0.00 |         - |          NA |
| ChiSquaredSfThreeDfFarTail |  20.775 ns |  14.9351 ns | 0.8186 ns |  1.22 |    0.04 |         - |          NA |
| ChiSquaredSfHundredDf      |  43.159 ns |   1.0530 ns | 0.0577 ns |  2.53 |    0.02 |         - |          NA |
| ChiSquaredSfFractionalDf   | 187.599 ns | 100.1474 ns | 5.4894 ns | 10.99 |    0.29 |         - |          NA |
| NormalQuantile             |  16.094 ns |   1.8531 ns | 0.1016 ns |  0.94 |    0.01 |         - |          NA |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.GlmBenchmarks-report-github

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

| Method       | SampleSize | Regressors | Mean      | Error     | StdDev   | Ratio | RatioSD | Gen0    | Gen1    | Allocated  | Alloc Ratio |
|------------- |----------- |----------- |----------:|----------:|---------:|------:|--------:|--------:|--------:|-----------:|------------:|
| **Lodestar_Glm** | **200**        | **1**          |  **17.31 μs** |  **0.612 μs** | **0.034 μs** |  **1.00** |    **0.00** |  **0.7324** |       **-** |   **12.16 KB** |        **1.00** |
| Accord_Glm   | 200        | 1          |  29.15 μs |  5.433 μs | 0.298 μs |  1.68 |    0.02 |  7.2021 |  0.3052 |  117.67 KB |        9.67 |
|              |            |            |           |           |          |       |         |         |         |            |             |
| **Lodestar_Glm** | **200**        | **3**          |  **21.15 μs** |  **3.621 μs** | **0.198 μs** |  **1.00** |    **0.01** |  **1.1597** |  **0.0305** |   **19.43 KB** |        **1.00** |
| Accord_Glm   | 200        | 3          |  53.13 μs | 13.176 μs | 0.722 μs |  2.51 |    0.04 | 10.2539 |  0.6104 |  168.44 KB |        8.67 |
|              |            |            |           |           |          |       |         |         |         |            |             |
| **Lodestar_Glm** | **2000**       | **1**          | **173.49 μs** | **30.872 μs** | **1.692 μs** |  **1.00** |    **0.01** |  **6.5918** |  **0.9766** |   **110.6 KB** |        **1.00** |
| Accord_Glm   | 2000       | 1          | 205.77 μs | 41.996 μs | 2.302 μs |  1.19 |    0.02 | 53.9551 | 16.6016 |  881.77 KB |        7.97 |
|              |            |            |           |           |          |       |         |         |         |            |             |
| **Lodestar_Glm** | **2000**       | **3**          | **200.66 μs** | **33.250 μs** | **1.823 μs** |  **1.00** |    **0.01** | **10.4980** |  **5.1270** |  **174.12 KB** |        **1.00** |
| Accord_Glm   | 2000       | 3          | 378.53 μs | 50.974 μs | 2.794 μs |  1.89 |    0.02 | 77.1484 | 33.6914 | 1265.51 KB |        7.27 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.GlmNegativeBinomialBenchmarks-report-github

_As of 2026-12-02, measured at commit `ee55277ce346b53065b27c3a55c6aca503d06dd9`._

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

| Method              | SampleSize | Mean        | Error      | StdDev    | Ratio | RatioSD | Gen0     | Gen1     | Gen2     | Allocated  | Alloc Ratio |
|-------------------- |----------- |------------:|-----------:|----------:|------:|--------:|---------:|---------:|---------:|-----------:|------------:|
| **Poisson**             | **200**        |    **15.16 μs** |   **2.329 μs** |  **0.128 μs** |  **1.00** |    **0.01** |   **0.7324** |        **-** |        **-** |   **12.16 KB** |        **1.00** |
| PoissonWithExposure | 200        |    30.25 μs |   4.143 μs |  0.227 μs |  2.00 |    0.02 |   1.2512 |   0.0305 |        - |   20.56 KB |        1.69 |
|                     |            |             |            |           |       |         |          |          |          |            |             |
| **Poisson**             | **20000**      | **2,139.75 μs** | **364.996 μs** | **20.007 μs** |  **1.00** |    **0.01** | **332.0313** | **332.0313** | **332.0313** | **1097.86 KB** |        **1.00** |
| PoissonWithExposure | 20000      | 3,836.09 μs | 286.667 μs | 15.713 μs |  1.79 |    0.02 | 546.8750 | 546.8750 | 546.8750 | 1877.93 KB |        1.71 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.GlmPoissonBenchmarks-report-github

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

| Method | MeanCount | Mean     | Error    | StdDev  | Gen0   | Gen1   | Allocated |
|------- |---------- |---------:|---------:|--------:|-------:|-------:|----------:|
| **Fit**    | **5**         | **158.8 μs** | **20.94 μs** | **1.15 μs** | **6.5918** | **0.9766** |  **110.6 KB** |
| **Fit**    | **50000**     | **165.6 μs** | **28.94 μs** | **1.59 μs** | **6.5918** | **0.9766** |  **110.6 KB** |
| **Fit**    | **5000000**   | **165.7 μs** | **43.50 μs** | **2.38 μs** | **6.5918** | **0.9766** |  **110.6 KB** |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.GlsBenchmarks-report-github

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

| Method       | SampleSize | Mean         | Error         | StdDev       | Ratio | RatioSD | Gen0     | Gen1     | Gen2     | Allocated  | Alloc Ratio |
|------------- |----------- |-------------:|--------------:|-------------:|------:|--------:|---------:|---------:|---------:|-----------:|------------:|
| **Lodestar_Gls** | **50**         |     **30.92 μs** |      **8.651 μs** |     **0.474 μs** |  **1.00** |    **0.02** |   **1.6479** |   **0.0610** |        **-** |   **27.16 KB** |        **1.00** |
| MathNet_Gls  | 50         |     33.97 μs |     15.308 μs |     0.839 μs |  1.10 |    0.03 |   2.0142 |   0.1221 |        - |   33.26 KB |        1.22 |
|              |            |              |               |              |       |         |          |          |          |            |             |
| **Lodestar_Gls** | **200**        |    **380.68 μs** |    **155.818 μs** |     **8.541 μs** |  **1.00** |    **0.03** |  **99.6094** |  **99.6094** |  **99.6094** |  **336.63 KB** |        **1.00** |
| MathNet_Gls  | 200        |  1,562.39 μs |    231.762 μs |    12.704 μs |  4.11 |    0.09 |  99.6094 |  99.6094 |  99.6094 |   370.4 KB |        1.10 |
|              |            |              |               |              |       |         |          |          |          |            |             |
| **Lodestar_Gls** | **500**        |  **3,094.09 μs** |    **865.147 μs** |    **47.422 μs** |  **1.00** |    **0.02** | **324.2188** | **324.2188** | **324.2188** | **2010.28 KB** |        **1.00** |
| MathNet_Gls  | 500        | 11,248.16 μs |  1,928.654 μs |   105.716 μs |  3.64 |    0.06 | 312.5000 | 296.8750 | 296.8750 | 2228.14 KB |        1.11 |
|              |            |              |               |              |       |         |          |          |          |            |             |
| **Lodestar_Gls** | **1000**       | **27,405.14 μs** |  **3,988.769 μs** |   **218.638 μs** |  **1.00** |    **0.01** | **281.2500** | **281.2500** | **281.2500** | **7924.32 KB** |        **1.00** |
| MathNet_Gls  | 1000       | 76,191.73 μs | 34,740.572 μs | 1,904.248 μs |  2.78 |    0.06 |        - |        - |        - | 8872.95 KB |        1.12 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.HacClusterBenchmarks-report-github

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

| Method    | SampleSize | Lags | Mean         | Error       | StdDev    | Ratio | RatioSD | Gen0     | Gen1     | Gen2     | Allocated | Alloc Ratio |
|---------- |----------- |----- |-------------:|------------:|----------:|------:|--------:|---------:|---------:|---------:|----------:|------------:|
| **Nonrobust** | **100**        | **4**    |    **21.622 μs** |   **1.5823 μs** | **0.0867 μs** |  **1.00** |    **0.00** |   **0.1526** |        **-** |        **-** |   **2.71 KB** |        **1.00** |
| Hc0       | 100        | 4    |     5.914 μs |   1.9431 μs | 0.1065 μs |  0.27 |    0.00 |   0.5188 |   0.0076 |        - |   8.48 KB |        3.13 |
| Hac       | 100        | 4    |    11.178 μs |   1.1507 μs | 0.0631 μs |  0.52 |    0.00 |   0.7629 |        - |        - |  12.66 KB |        4.67 |
| Cluster   | 100        | 4    |     5.288 μs |   0.7403 μs | 0.0406 μs |  0.24 |    0.00 |   0.5798 |        - |        - |   9.52 KB |        3.51 |
|           |            |      |              |             |           |       |         |          |          |          |           |             |
| **Nonrobust** | **10000**      | **4**    |   **262.474 μs** |  **54.2518 μs** | **2.9737 μs** |  **1.00** |    **0.01** |   **4.3945** |   **0.9766** |        **-** |  **80.05 KB** |        **1.00** |
| Hc0       | 10000      | 4    |   530.038 μs |  41.5327 μs | 2.2765 μs |  2.02 |    0.02 | 124.0234 | 124.0234 | 124.0234 | 472.63 KB |        5.90 |
| Hac       | 10000      | 4    | 1,190.320 μs | 147.6991 μs | 8.0959 μs |  4.54 |    0.05 | 248.0469 | 248.0469 | 248.0469 | 863.61 KB |       10.79 |
| Cluster   | 10000      | 4    |   477.671 μs |  44.1935 μs | 2.4224 μs |  1.82 |    0.02 | 124.0234 | 124.0234 | 124.0234 | 564.99 KB |        7.06 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.KolmogorovDurbinBenchmarks-report-github

_As of 2026-11-17, measured at commit `e501d10d5f1f806836c305d556184ea4d8a7e60a`._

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

| Method     | SampleSize | Mean         | Error       | StdDev     | Gen0    | Gen1    | Gen2    | Allocated |
|----------- |----------- |-------------:|------------:|-----------:|--------:|--------:|--------:|----------:|
| **Asymptotic** | **100**        |     **8.622 μs** |   **0.4475 μs** |  **0.0245 μs** |  **0.1831** |       **-** |       **-** |   **4.73 KB** |
| **Asymptotic** | **280**        |   **122.680 μs** |  **15.8025 μs** |  **0.8662 μs** |  **0.9766** |       **-** |       **-** |   **24.7 KB** |
| **Asymptotic** | **20000**      | **1,286.454 μs** | **382.4531 μs** | **20.9635 μs** | **99.6094** | **99.6094** | **99.6094** | **352.77 KB** |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.KsAutoBenchmarks-report-github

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

| Method            | SampleSize | Mean        | Error      | StdDev    | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|------------------ |----------- |------------:|-----------:|----------:|------:|--------:|-------:|----------:|------------:|
| **Before_Asymptotic** | **1000**       |    **12.57 μs** |   **2.276 μs** |  **0.125 μs** |  **1.00** |    **0.01** | **0.9613** |  **15.73 KB** |        **1.00** |
| After_Auto        | 1000       |    14.63 μs |   1.656 μs |  0.091 μs |  1.16 |    0.01 | 0.9460 |  15.67 KB |        1.00 |
|                   |            |             |            |           |       |         |        |           |             |
| **Before_Asymptotic** | **10000**      | **1,306.05 μs** | **698.310 μs** | **38.277 μs** |  **1.00** |    **0.04** | **7.8125** |  **156.3 KB** |        **1.00** |
| After_Auto        | 10000      |   999.57 μs | 100.465 μs |  5.507 μs |  0.77 |    0.02 | 7.8125 |  156.3 KB |        1.00 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.KsExactTableBenchmarks-report-github

_As of 2026-11-19, measured at commit `9336c7aaf27dfc658cb7d852f6b6e5d7d7b89264`._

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

| Method        | Shape    | Mean        | Error      | StdDev    | Gen0   | Allocated |
|-------------- |--------- |------------:|-----------:|----------:|-------:|----------:|
| **TwoSidedExact** | **999x1001** | **3,452.34 μs** | **413.997 μs** | **22.693 μs** |      **-** |  **39.28 KB** |
| **TwoSidedExact** | **99x101**   |    **48.67 μs** |   **2.297 μs** |  **0.126 μs** | **0.2441** |   **4.12 KB** |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.LeastSquaresRoutingBenchmarks-report-github

_As of 2026-12-02, measured at commit `ee55277ce346b53065b27c3a55c6aca503d06dd9`._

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

### Lodestar.Stats.Benchmarks.MannWhitneyExactBenchmarks-report-github

_As of 2026-11-19, measured at commit `9336c7aaf27dfc658cb7d852f6b6e5d7d7b89264`._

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

| Method | Shape   | Mean     | Error    | StdDev   | Gen0      | Gen1      | Gen2      | Allocated |
|------- |-------- |---------:|---------:|---------:|----------:|----------:|----------:|----------:|
| **Exact**  | **141x141** | **553.2 ms** | **125.1 ms** |  **6.86 ms** | **1000.0000** | **1000.0000** | **1000.0000** |  **43.23 MB** |
| **Exact**  | **8x2500**  | **457.4 ms** | **227.1 ms** | **12.45 ms** |         **-** |         **-** |         **-** |    **2.9 MB** |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.MathNetInteropBenchmarks-report-github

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

| Method           | Size | Mean          | Error       | StdDev     | Gen0    | Gen1    | Gen2    | Allocated  |
|----------------- |----- |--------------:|------------:|-----------:|--------:|--------:|--------:|-----------:|
| **Diagonal**         | **1000** |      **2.269 μs** |   **2.4076 μs** |  **0.1320 μs** |  **0.9613** |  **0.0420** |       **-** |   **15.75 KB** |
| SparseDense      | 1000 |  1,179.777 μs | 114.5786 μs |  6.2804 μs |  5.8594 |       - |       - |  126.59 KB |
| ToSparseSorted   | 1000 |      9.328 μs |   4.0018 μs |  0.2194 μs |  7.4768 |  0.9308 |       - |  122.69 KB |
| ToSparseReversed | 1000 |     51.176 μs |  29.1840 μs |  1.5997 μs |  7.6904 |  2.5024 |       - |  126.63 KB |
| **Diagonal**         | **4000** |      **9.775 μs** |   **0.9006 μs** |  **0.0494 μs** |  **3.8300** |  **0.2136** |       **-** |   **62.63 KB** |
| SparseDense      | 4000 | 19,000.261 μs | 744.5208 μs | 40.8097 μs |       - |       - |       - | 1909.55 KB |
| ToSparseSorted   | 4000 |    394.554 μs | 192.3934 μs | 10.5457 μs | 11.7188 | 11.2305 | 11.2305 | 1893.95 KB |
| ToSparseReversed | 4000 |    802.618 μs | 117.8468 μs |  6.4596 μs |  8.7891 |  7.8125 |  7.8125 | 1909.57 KB |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.MetaNumericsStatsBenchmarks-report-github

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

| Method                         | SampleSize | Mean            | Error         | StdDev        | Ratio  | RatioSD | Gen0   | Allocated | Alloc Ratio |
|------------------------------- |----------- |----------------:|--------------:|--------------:|-------:|--------:|-------:|----------:|------------:|
| **Lodestar_StudentT**              | **100**        |     **2,677.37 ns** |     **217.08 ns** |     **11.899 ns** |   **1.00** |    **0.01** | **0.0038** |      **64 B** |        **1.00** |
| MetaNumerics_StudentT          | 100        |     1,506.83 ns |     184.58 ns |     10.117 ns |   0.56 |    0.00 | 0.0057 |     104 B |        1.62 |
| Lodestar_MannWhitney           | 100        |     1,141.11 ns |     142.65 ns |      7.819 ns |   0.43 |    0.00 |      - |         - |        0.00 |
| MetaNumerics_MannWhitney       | 100        |     2,035.20 ns |     193.41 ns |     10.602 ns |   0.76 |    0.00 | 0.0687 |    1176 B |       18.38 |
| Lodestar_KruskalWallis         | 100        |     3,329.60 ns |   1,548.24 ns |     84.864 ns |   1.24 |    0.03 |      - |      32 B |        0.50 |
| MetaNumerics_KruskalWallis     | 100        |     4,742.59 ns |     763.94 ns |     41.874 ns |   1.77 |    0.02 | 0.1068 |    1896 B |       29.62 |
| Lodestar_KolmogorovSmirnov     | 100        |     1,247.66 ns |     115.19 ns |      6.314 ns |   0.47 |    0.00 | 0.0973 |    1648 B |       25.75 |
| MetaNumerics_KolmogorovSmirnov | 100        |     1,954.01 ns |     735.73 ns |     40.328 ns |   0.73 |    0.01 | 0.0687 |    1168 B |       18.25 |
| Lodestar_OneWayAnova           | 100        |       842.70 ns |      98.15 ns |      5.380 ns |   0.31 |    0.00 | 0.0019 |      32 B |        0.50 |
| MetaNumerics_OneWayAnova       | 100        |     2,006.43 ns |      70.09 ns |      3.842 ns |   0.75 |    0.00 | 0.0420 |     744 B |       11.62 |
| Lodestar_Wilcoxon              | 100        |       632.90 ns |     145.68 ns |      7.985 ns |   0.24 |    0.00 | 0.0505 |     856 B |       13.38 |
| MetaNumerics_Wilcoxon          | 100        |       546.67 ns |      99.73 ns |      5.467 ns |   0.20 |    0.00 | 0.0582 |     976 B |       15.25 |
| Lodestar_FisherExact           | 100        |       250.63 ns |      47.89 ns |      2.625 ns |   0.09 |    0.00 |      - |         - |        0.00 |
| MetaNumerics_FisherExact       | 100        |       837.78 ns |      83.74 ns |      4.590 ns |   0.31 |    0.00 | 0.0563 |     944 B |       14.75 |
| Lodestar_ChiSquare             | 100        |        60.74 ns |      11.29 ns |      0.619 ns |   0.02 |    0.00 | 0.0100 |     168 B |        2.62 |
| MetaNumerics_ChiSquare         | 100        |       382.60 ns |      70.07 ns |      3.841 ns |   0.14 |    0.00 | 0.0577 |     968 B |       15.12 |
|                                |            |                 |               |               |        |         |        |           |             |
| **Lodestar_StudentT**              | **10000**      |    **25,965.38 ns** |   **3,172.00 ns** |    **173.868 ns** |  **1.000** |    **0.01** |      **-** |      **64 B** |        **1.00** |
| MetaNumerics_StudentT          | 10000      |   127,112.54 ns |  11,636.79 ns |    637.852 ns |  4.896 |    0.04 |      - |     104 B |        1.62 |
| Lodestar_MannWhitney           | 10000      |   269,353.51 ns |  17,030.76 ns |    933.513 ns | 10.374 |    0.07 |      - |         - |        0.00 |
| MetaNumerics_MannWhitney       | 10000      | 1,359,426.87 ns | 359,604.94 ns | 19,711.160 ns | 52.357 |    0.72 | 3.9063 |   80379 B |    1,255.92 |
| Lodestar_KruskalWallis         | 10000      |   636,101.86 ns |  46,716.67 ns |  2,560.698 ns | 24.499 |    0.17 |      - |      33 B |        0.52 |
| MetaNumerics_KruskalWallis     | 10000      | 2,367,705.32 ns | 465,370.41 ns | 25,508.523 ns | 91.190 |    1.00 | 3.9063 |  120702 B |    1,885.97 |
| Lodestar_KolmogorovSmirnov     | 10000      | 1,021,060.61 ns | 265,072.78 ns | 14,529.534 ns | 39.325 |    0.54 | 7.8125 |  160051 B |    2,500.80 |
| MetaNumerics_KolmogorovSmirnov | 10000      | 1,618,364.61 ns |  81,687.75 ns |  4,477.581 ns | 62.330 |    0.39 | 3.9063 |   80371 B |    1,255.80 |
| Lodestar_OneWayAnova           | 10000      |    41,093.54 ns |   4,568.35 ns |    250.406 ns |  1.583 |    0.01 |      - |      32 B |        0.50 |
| MetaNumerics_OneWayAnova       | 10000      |   189,075.84 ns |   4,257.29 ns |    233.356 ns |  7.282 |    0.04 |      - |     744 B |       11.62 |
| Lodestar_Wilcoxon              | 10000      |   107,101.66 ns |  52,537.91 ns |  2,879.780 ns |  4.125 |    0.10 | 4.7607 |   80056 B |    1,250.88 |
| MetaNumerics_Wilcoxon          | 10000      |   191,860.50 ns |  21,382.79 ns |  1,172.063 ns |  7.389 |    0.06 | 4.6387 |   80176 B |    1,252.75 |
| Lodestar_FisherExact           | 10000      |       237.34 ns |      13.42 ns |      0.736 ns |  0.009 |    0.00 |      - |         - |        0.00 |
| MetaNumerics_FisherExact       | 10000      |       843.03 ns |     120.35 ns |      6.597 ns |  0.032 |    0.00 | 0.0563 |     944 B |       14.75 |
| Lodestar_ChiSquare             | 10000      |        61.11 ns |      19.15 ns |      1.050 ns |  0.002 |    0.00 | 0.0100 |     168 B |        2.62 |
| MetaNumerics_ChiSquare         | 10000      |       368.92 ns |      56.57 ns |      3.101 ns |  0.014 |    0.00 | 0.0577 |     968 B |       15.12 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.MultinomialLogitBenchmarks-report-github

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

| Method   | SampleSize | Mean        | Error     | StdDev    | Ratio | RatioSD | Gen0     | Gen1     | Allocated  | Alloc Ratio |
|--------- |----------- |------------:|----------:|----------:|------:|--------:|---------:|---------:|-----------:|------------:|
| **Lodestar** | **200**        |    **77.07 μs** |  **16.63 μs** |  **0.912 μs** |  **1.00** |    **0.01** |   **1.0986** |        **-** |   **19.24 KB** |        **1.00** |
| Accord   | 200        |   511.01 μs | 209.45 μs | 11.480 μs |  6.63 |    0.15 |  88.8672 |   7.8125 | 1466.83 KB |       76.23 |
|          |            |             |           |           |       |         |          |          |            |             |
| **Lodestar** | **2000**       |   **743.89 μs** | **119.58 μs** |  **6.554 μs** |  **1.00** |    **0.01** |   **7.8125** |   **0.9766** |  **131.74 KB** |        **1.00** |
| Accord   | 2000       | 4,143.54 μs | 174.50 μs |  9.565 μs |  5.57 |    0.04 | 734.3750 | 359.3750 | 12015.2 KB |       91.20 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.OlsBenchmarks-report-github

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

| Method       | SampleSize | Mean        | Error      | StdDev    | Ratio | RatioSD | Gen0     | Gen1     | Gen2     | Allocated  | Alloc Ratio |
|------------- |----------- |------------:|-----------:|----------:|------:|--------:|---------:|---------:|---------:|-----------:|------------:|
| **Lodestar_Ols** | **100**        |    **22.27 μs** |  **13.372 μs** |  **0.733 μs** |  **1.00** |    **0.04** |   **0.1526** |        **-** |        **-** |    **2.71 KB** |        **1.00** |
| Accord_Ols   | 100        |   132.58 μs |  14.993 μs |  0.822 μs |  5.96 |    0.18 |   2.4414 |        - |        - |      43 KB |       15.86 |
| MathNet_Ols  | 100        |    16.42 μs |   5.909 μs |  0.324 μs |  0.74 |    0.02 |   2.1973 |   0.0610 |        - |   35.75 KB |       13.19 |
|              |            |             |            |           |       |         |          |          |          |            |             |
| **Lodestar_Ols** | **10000**      |   **257.76 μs** |   **3.918 μs** |  **0.215 μs** |  **1.00** |    **0.00** |   **4.3945** |   **0.9766** |        **-** |   **80.05 KB** |        **1.00** |
| Accord_Ols   | 10000      | 2,521.01 μs | 287.955 μs | 15.784 μs |  9.78 |    0.05 | 214.8438 | 195.3125 |        - | 3523.47 KB |       44.01 |
| MathNet_Ols  | 10000      |   922.93 μs | 313.594 μs | 17.189 μs |  3.58 |    0.06 | 443.3594 | 443.3594 | 443.3594 | 1766.84 KB |       22.07 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.QuantileBenchmarks-report-github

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

| Method                       | Mean          | Error       | StdDev     | Median        | Ratio | RatioSD | Allocated | Alloc Ratio |
|----------------------------- |--------------:|------------:|-----------:|--------------:|------:|--------:|----------:|------------:|
| NormalQuantile               |     0.0063 ns |   0.1989 ns |  0.0109 ns |     0.0000 ns |     ? |       ? |         - |           ? |
| NormalQuantileFarTail        |     0.0193 ns |   0.1695 ns |  0.0093 ns |     0.0237 ns |     ? |       ? |         - |           ? |
| StudentQuantile              | 7,411.1099 ns | 531.6730 ns | 29.1428 ns | 7,423.4513 ns |     ? |       ? |         - |           ? |
| StudentQuantileCauchyFarTail | 1,314.9819 ns | 173.2545 ns |  9.4967 ns | 1,314.3617 ns |     ? |       ? |         - |           ? |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.RankTestBenchmarks-report-github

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

| Method                    | SampleSize | Ties  | Mean       | Error       | StdDev    | Gen0     | Gen1     | Gen2     | Allocated  |
|-------------------------- |----------- |------ |-----------:|------------:|----------:|---------:|---------:|---------:|-----------:|
| **KruskalWallisTest**         | **10000**      | **False** |   **671.9 μs** |   **277.31 μs** |  **15.20 μs** |        **-** |        **-** |        **-** |       **81 B** |
| WilcoxonPaired            | 10000      | False |   125.4 μs |    13.18 μs |   0.72 μs |   4.6387 |        - |        - |    80056 B |
| KruskalWallisManyGroups   | 10000      | False |   281.0 μs |    33.14 μs |   1.82 μs |  83.0078 |  83.0078 |  83.0078 |   741656 B |
| WilcoxonPooledDifferences | 10000      | False |   519.7 μs |    70.05 μs |   3.84 μs |        - |        - |        - |          - |
| MannWhitneyTest           | 10000      | False |   230.5 μs |    31.56 μs |   1.73 μs |        - |        - |        - |          - |
| **KruskalWallisTest**         | **10000**      | **True**  |   **310.3 μs** |   **185.68 μs** |  **10.18 μs** |        **-** |        **-** |        **-** |       **81 B** |
| WilcoxonPaired            | 10000      | True  |   115.2 μs |    20.26 μs |   1.11 μs |   4.7607 |        - |        - |    80056 B |
| KruskalWallisManyGroups   | 10000      | True  |   254.8 μs |   102.70 μs |   5.63 μs |  83.0078 |  83.0078 |  83.0078 |   741656 B |
| WilcoxonPooledDifferences | 10000      | True  |   325.6 μs |    56.69 μs |   3.11 μs |        - |        - |        - |          - |
| MannWhitneyTest           | 10000      | True  |   183.0 μs |    37.42 μs |   2.05 μs |        - |        - |        - |          - |
| **KruskalWallisTest**         | **100000**     | **False** | **6,835.1 μs** |   **362.84 μs** |  **19.89 μs** |        **-** |        **-** |        **-** |       **88 B** |
| WilcoxonPaired            | 100000     | False | 2,031.1 μs |   328.42 μs |  18.00 μs | 113.2813 | 113.2813 | 113.2813 |   800172 B |
| KruskalWallisManyGroups   | 100000     | False | 2,162.7 μs | 2,596.18 μs | 142.31 μs | 492.1875 | 492.1875 | 492.1875 |  5062681 B |
| WilcoxonPooledDifferences | 100000     | False | 8,929.0 μs | 1,519.19 μs |  83.27 μs | 484.3750 | 484.3750 | 484.3750 | 19462709 B |
| MannWhitneyTest           | 100000     | False | 2,849.9 μs |   591.50 μs |  32.42 μs |        - |        - |        - |          - |
| **KruskalWallisTest**         | **100000**     | **True**  | **3,063.2 μs** |   **477.07 μs** |  **26.15 μs** |        **-** |        **-** |        **-** |       **84 B** |
| WilcoxonPaired            | 100000     | True  | 1,519.7 μs |   327.13 μs |  17.93 μs | 119.1406 | 119.1406 | 119.1406 |   800175 B |
| KruskalWallisManyGroups   | 100000     | True  | 1,802.0 μs |    39.31 μs |   2.15 μs | 503.9063 | 503.9063 | 503.9063 |  5062686 B |
| WilcoxonPooledDifferences | 100000     | True  | 8,102.5 μs | 3,296.37 μs | 180.69 μs | 531.2500 | 531.2500 | 531.2500 | 19281691 B |
| MannWhitneyTest           | 100000     | True  | 1,788.6 μs |    76.93 μs |   4.22 μs |        - |        - |        - |          - |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.RobustCovarianceBenchmarks-report-github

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

| Method | SampleSize | Covariance | Mean       | Error       | StdDev     | Gen0     | Gen1     | Gen2     | Allocated |
|------- |----------- |----------- |-----------:|------------:|-----------:|---------:|---------:|---------:|----------:|
| **Fit**    | **100**        | **Nonrobust**  |  **21.635 μs** |   **5.9576 μs** |  **0.3266 μs** |   **0.1526** |        **-** |        **-** |   **2.66 KB** |
| **Fit**    | **100**        | **Hc0**        |   **5.733 μs** |   **0.6094 μs** |  **0.0334 μs** |   **0.5112** |        **-** |        **-** |   **8.44 KB** |
| **Fit**    | **100**        | **Hc1**        |   **5.711 μs** |   **0.3342 μs** |  **0.0183 μs** |   **0.5112** |        **-** |        **-** |   **8.44 KB** |
| **Fit**    | **100**        | **Hc2**        |   **6.662 μs** |   **3.2788 μs** |  **0.1797 μs** |   **0.5646** |   **0.0076** |        **-** |   **9.24 KB** |
| **Fit**    | **100**        | **Hc3**        |   **6.825 μs** |   **1.3404 μs** |  **0.0735 μs** |   **0.5646** |   **0.0076** |        **-** |   **9.24 KB** |
| **Fit**    | **10000**      | **Nonrobust**  | **262.606 μs** |  **43.8316 μs** |  **2.4026 μs** |   **4.3945** |   **0.9766** |        **-** |  **80.01 KB** |
| **Fit**    | **10000**      | **Hc0**        | **529.488 μs** | **141.7339 μs** |  **7.7689 μs** | **124.0234** | **124.0234** | **124.0234** | **472.58 KB** |
| **Fit**    | **10000**      | **Hc1**        | **536.706 μs** | **165.5864 μs** |  **9.0763 μs** | **124.0234** | **124.0234** | **124.0234** | **472.58 KB** |
| **Fit**    | **10000**      | **Hc2**        | **618.766 μs** | **246.7039 μs** | **13.5227 μs** | **124.0234** | **124.0234** | **124.0234** | **550.73 KB** |
| **Fit**    | **10000**      | **Hc3**        | **592.042 μs** |  **88.1869 μs** |  **4.8338 μs** | **124.0234** | **124.0234** | **124.0234** | **550.73 KB** |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.SerialCorrelationBenchmarks-report-github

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

| Method                         | SampleSize | Mean      | Error      | StdDev    | Ratio | RatioSD | Gen0   | Gen1   | Allocated | Alloc Ratio |
|------------------------------- |----------- |----------:|-----------:|----------:|------:|--------:|-------:|-------:|----------:|------------:|
| **LodestarAutocorrelation**        | **200**        |  **2.360 μs** |  **0.1622 μs** | **0.0089 μs** |  **1.00** |    **0.00** | **0.1564** |      **-** |    **2624 B** |        **1.00** |
| CortexAutocorrelation          | 200        |  8.299 μs |  1.4686 μs | 0.0805 μs |  3.52 |    0.03 |      - |      - |     192 B |        0.07 |
| LodestarPartialAutocorrelation | 200        |  2.389 μs |  0.2034 μs | 0.0111 μs |  1.01 |    0.01 | 0.1678 |      - |    2816 B |        1.07 |
| CortexPartialAutocorrelation   | 200        |  8.594 μs |  0.2031 μs | 0.0111 μs |  3.64 |    0.01 | 0.0458 |      - |     768 B |        0.29 |
| LodestarLjungBox               | 200        |  2.715 μs |  0.4454 μs | 0.0244 μs |  1.15 |    0.01 | 0.1373 |      - |    2344 B |        0.89 |
| CortexLjungBox                 | 200        |  8.695 μs |  0.9424 μs | 0.0517 μs |  3.68 |    0.02 |      - |      - |     224 B |        0.09 |
|                                |            |           |            |           |       |         |        |        |           |             |
| **LodestarAutocorrelation**        | **2000**       | **25.164 μs** |  **3.7354 μs** | **0.2048 μs** |  **1.00** |    **0.01** | **1.0071** |      **-** |   **17024 B** |        **1.00** |
| CortexAutocorrelation          | 2000       | 88.705 μs | 25.1079 μs | 1.3762 μs |  3.53 |    0.05 |      - |      - |     192 B |        0.01 |
| LodestarPartialAutocorrelation | 2000       | 25.517 μs |  3.3972 μs | 0.1862 μs |  1.01 |    0.01 | 1.0071 |      - |   17216 B |        1.01 |
| CortexPartialAutocorrelation   | 2000       | 88.339 μs | 33.0903 μs | 1.8138 μs |  3.51 |    0.07 |      - |      - |     768 B |        0.05 |
| LodestarLjungBox               | 2000       | 26.003 μs |  6.2573 μs | 0.3430 μs |  1.03 |    0.01 | 0.9766 | 0.0305 |   16744 B |        0.98 |
| CortexLjungBox                 | 2000       | 87.359 μs |  6.8633 μs | 0.3762 μs |  3.47 |    0.03 |      - |      - |     224 B |        0.01 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.StationarityBenchmarks-report-github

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

| Method                        | SampleSize | Mean         | Error         | StdDev      | Ratio | RatioSD | Gen0     | Gen1     | Gen2     | Allocated  | Alloc Ratio |
|------------------------------ |----------- |-------------:|--------------:|------------:|------:|--------:|---------:|---------:|---------:|-----------:|------------:|
| **LodestarAugmentedDickeyFuller** | **200**        |   **3,889.2 ns** |     **911.92 ns** |    **49.99 ns** |  **1.00** |    **0.02** |   **1.4648** |   **0.0381** |        **-** |   **23.94 KB** |        **1.00** |
| LodestarAdfAutolag            | 200        |  14,197.4 ns |   2,199.52 ns |   120.56 ns |  3.65 |    0.05 |   4.0588 |   0.5646 |        - |   66.62 KB |        2.78 |
| CortexAugmentedDickeyFuller   | 200        |  13,665.5 ns |   2,145.10 ns |   117.58 ns |  3.51 |    0.05 |   0.9766 |   0.0305 |        - |   16.18 KB |        0.68 |
| LodestarKpss                  | 200        |   1,992.4 ns |      57.42 ns |     3.15 ns |  0.51 |    0.01 |   0.1030 |        - |        - |    1.69 KB |        0.07 |
| CortexKpss                    | 200        |   2,096.7 ns |     394.51 ns |    21.62 ns |  0.54 |    0.01 |   0.2098 |        - |        - |    3.43 KB |        0.14 |
| LodestarDecompose             | 200        |     907.4 ns |     162.67 ns |     8.92 ns |  0.23 |    0.00 |   0.3977 |   0.0048 |        - |     6.5 KB |        0.27 |
| CortexDecompose               | 200        |   1,441.6 ns |     287.86 ns |    15.78 ns |  0.37 |    0.01 |   0.4997 |   0.0076 |        - |    8.16 KB |        0.34 |
|                               |            |              |               |             |       |         |          |          |          |            |             |
| **LodestarAugmentedDickeyFuller** | **2000**       |  **68,807.1 ns** |  **15,703.77 ns** |   **860.78 ns** |  **1.00** |    **0.02** |  **30.2734** |  **30.2734** |  **30.2734** |  **234.89 KB** |        **1.00** |
| LodestarAdfAutolag            | 2000       | 578,405.1 ns | 175,444.26 ns | 9,616.69 ns |  8.41 |    0.15 | 249.0234 | 249.0234 | 249.0234 | 1001.33 KB |        4.26 |
| CortexAugmentedDickeyFuller   | 2000       | 161,407.3 ns |  86,710.41 ns | 4,752.89 ns |  2.35 |    0.07 |  30.2734 |  30.2734 |  30.2734 |  142.76 KB |        0.61 |
| LodestarKpss                  | 2000       |  49,807.7 ns |  10,349.81 ns |   567.31 ns |  0.72 |    0.01 |   0.9155 |        - |        - |   15.75 KB |        0.07 |
| CortexKpss                    | 2000       |  50,169.5 ns |   8,933.23 ns |   489.66 ns |  0.73 |    0.01 |   1.8921 |        - |        - |   31.55 KB |        0.13 |
| LodestarDecompose             | 2000       |   9,029.1 ns |   4,305.17 ns |   235.98 ns |  0.13 |    0.00 |   3.8300 |   0.4120 |        - |   62.75 KB |        0.27 |
| CortexDecompose               | 2000       |  14,607.2 ns |   3,707.56 ns |   203.22 ns |  0.21 |    0.00 |   4.7913 |   0.4730 |        - |   78.48 KB |        0.33 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.StatsBenchmarks-report-github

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

| Method              | SampleSize | Mean            | Error           | StdDev        | Ratio   | RatioSD | Gen0     | Gen1     | Gen2     | Allocated | Alloc Ratio |
|-------------------- |----------- |----------------:|----------------:|--------------:|--------:|--------:|---------:|---------:|---------:|----------:|------------:|
| **LodestarWelchT**      | **100**        |     **3,522.99 ns** |       **215.45 ns** |     **11.810 ns** |    **1.00** |    **0.00** |        **-** |        **-** |        **-** |         **-** |          **NA** |
| AccordWelchT        | 100        |    19,430.87 ns |     5,988.33 ns |    328.241 ns |    5.52 |    0.08 |        - |        - |        - |     392 B |          NA |
| LodestarMannWhitney | 100        |     1,157.47 ns |       418.43 ns |     22.936 ns |    0.33 |    0.01 |        - |        - |        - |         - |          NA |
| AccordMannWhitney   | 100        |    11,721.87 ns |     1,158.47 ns |     63.500 ns |    3.33 |    0.02 |   1.3885 |   0.0458 |        - |   23336 B |          NA |
| LodestarChiSquare   | 100        |        60.70 ns |        13.72 ns |      0.752 ns |    0.02 |    0.00 |   0.0100 |        - |        - |     168 B |          NA |
| AccordChiSquare     | 100        |       114.82 ns |        48.18 ns |      2.641 ns |    0.03 |    0.00 |   0.0100 |        - |        - |     168 B |          NA |
|                     |            |                 |                 |               |         |         |          |          |          |           |             |
| **LodestarWelchT**      | **10000**      |    **25,787.05 ns** |     **6,701.62 ns** |    **367.338 ns** |   **1.000** |    **0.02** |        **-** |        **-** |        **-** |         **-** |          **NA** |
| AccordWelchT        | 10000      |    65,720.14 ns |     7,251.60 ns |    397.485 ns |   2.549 |    0.03 |        - |        - |        - |     392 B |          NA |
| LodestarMannWhitney | 10000      |   219,654.91 ns |    23,089.48 ns |  1,265.612 ns |   8.519 |    0.11 |        - |        - |        - |         - |          NA |
| AccordMannWhitney   | 10000      | 8,869,123.81 ns | 1,231,773.79 ns | 67,517.678 ns | 343.983 |    4.79 | 234.3750 | 234.3750 | 234.3750 | 2241217 B |          NA |
| LodestarChiSquare   | 10000      |        61.08 ns |        11.29 ns |      0.619 ns |   0.002 |    0.00 |   0.0100 |        - |        - |     168 B |          NA |
| AccordChiSquare     | 10000      |       113.32 ns |        24.19 ns |      1.326 ns |   0.004 |    0.00 |   0.0100 |        - |        - |     168 B |          NA |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.VarianceAndFitBenchmarks-report-github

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

| Method                   | GroupSize | Mean         | Error         | StdDev       | Ratio | RatioSD | Gen0    | Gen1   | Allocated | Alloc Ratio |
|------------------------- |---------- |-------------:|--------------:|-------------:|------:|--------:|--------:|-------:|----------:|------------:|
| **Lodestar_Levene**          | **100**       |   **1,448.7 ns** |      **79.85 ns** |      **4.38 ns** |  **1.00** |    **0.00** |  **0.3014** | **0.0019** |    **5072 B** |       **1.000** |
| Accord_Levene            | 100       |   2,024.8 ns |     731.67 ns |     40.11 ns |  1.40 |    0.02 |  0.3242 |      - |    5480 B |       1.080 |
| Lodestar_Bartlett        | 100       |     274.2 ns |      32.41 ns |      1.78 ns |  0.19 |    0.00 |  0.0048 |      - |      80 B |       0.016 |
| Accord_Bartlett          | 100       |     500.3 ns |      16.72 ns |      0.92 ns |  0.35 |    0.00 |  0.0095 |      - |     168 B |       0.033 |
| Lodestar_Binomial        | 100       |     478.9 ns |      57.17 ns |      3.13 ns |  0.33 |    0.00 |  0.0029 |      - |      48 B |       0.009 |
| Accord_Binomial          | 100       |   2,300.6 ns |     740.01 ns |     40.56 ns |  1.59 |    0.02 |  0.1297 |      - |    2216 B |       0.437 |
| Lodestar_AndersonDarling | 100       |   4,921.2 ns |   1,071.35 ns |     58.72 ns |  3.40 |    0.04 |  0.0534 |      - |    1000 B |       0.197 |
| Accord_AndersonDarling   | 100       |   3,515.8 ns |   1,471.31 ns |     80.65 ns |  2.43 |    0.05 |  0.0648 |      - |    1096 B |       0.216 |
| Lodestar_ClopperPearson  | 100       |   2,847.6 ns |     230.52 ns |     12.64 ns |  1.97 |    0.01 |       - |      - |      48 B |       0.009 |
|                          |           |              |               |              |       |         |         |        |           |             |
| **Lodestar_Levene**          | **10000**     | **162,105.2 ns** | **128,543.77 ns** |  **7,045.92 ns** | **1.001** |    **0.05** | **28.5645** |      **-** |  **480272 B** |       **1.000** |
| Accord_Levene            | 10000     | 853,095.9 ns | 198,253.92 ns | 10,866.97 ns | 5.269 |    0.20 | 28.3203 | 6.8359 |  480681 B |       1.001 |
| Lodestar_Bartlett        | 10000     |  27,231.2 ns |   6,827.29 ns |    374.23 ns | 0.168 |    0.01 |       - |      - |      80 B |       0.000 |
| Accord_Bartlett          | 10000     |  53,865.6 ns |   4,415.48 ns |    242.03 ns | 0.333 |    0.01 |       - |      - |     168 B |       0.000 |
| Lodestar_Binomial        | 10000     |     627.6 ns |     169.34 ns |      9.28 ns | 0.004 |    0.00 |  0.0029 |      - |      48 B |       0.000 |
| Accord_Binomial          | 10000     | 484,477.3 ns | 160,205.77 ns |  8,781.42 ns | 2.992 |    0.12 | 11.7188 | 2.9297 |  200216 B |       0.417 |
| Lodestar_AndersonDarling | 10000     | 882,880.5 ns | 267,318.02 ns | 14,652.60 ns | 5.453 |    0.22 |  3.9063 |      - |   80201 B |       0.167 |
| Accord_AndersonDarling   | 10000     |           NA |            NA |           NA |     ? |       ? |      NA |     NA |        NA |           ? |
| Lodestar_ClopperPearson  | 10000     |   7,355.4 ns |   1,751.73 ns |     96.02 ns | 0.045 |    0.00 |       - |      - |      48 B |       0.000 |

Benchmarks with issues:
  VarianceAndFitBenchmarks.Accord_AndersonDarling: ShortRun(IterationCount=3, LaunchCount=1, WarmupCount=3) [GroupSize=10000]

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.VectorAutoregressionBenchmarks-report-github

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

| Method | SampleSize | Variables | Lags | Mean         | Error      | StdDev     | Gen0     | Gen1     | Gen2     | Allocated  |
|------- |----------- |---------- |----- |-------------:|-----------:|-----------:|---------:|---------:|---------:|-----------:|
| **Fit**    | **500**        | **2**         | **1**    |     **8.468 μs** |   **1.744 μs** |  **0.0956 μs** |   **2.9755** |   **0.3662** |        **-** |    **48.8 KB** |
| **Fit**    | **500**        | **2**         | **4**    |    **20.862 μs** |  **10.829 μs** |  **0.5936 μs** |   **5.8899** |   **1.4648** |        **-** |   **96.57 KB** |
| **Fit**    | **500**        | **5**         | **1**    |    **29.743 μs** |  **21.581 μs** |  **1.1830 μs** |   **6.7444** |   **1.3428** |        **-** |  **110.33 KB** |
| **Fit**    | **500**        | **5**         | **4**    |    **83.662 μs** |  **24.669 μs** |  **1.3522 μs** |  **14.2822** |   **7.0801** |        **-** |  **234.73 KB** |
| **Fit**    | **5000**       | **2**         | **1**    |   **122.360 μs** |  **27.976 μs** |  **1.5334 μs** |  **73.9746** |  **73.9746** |  **73.9746** |  **470.76 KB** |
| **Fit**    | **5000**       | **2**         | **4**    |   **340.379 μs** |   **4.483 μs** |  **0.2457 μs** | **222.1680** | **222.1680** | **222.1680** |  **940.47 KB** |
| **Fit**    | **5000**       | **5**         | **1**    |   **428.511 μs** | **119.967 μs** |  **6.5758 μs** | **142.5781** | **142.5781** | **142.5781** | **1059.67 KB** |
| **Fit**    | **5000**       | **5**         | **4**    | **1,345.467 μs** | **420.590 μs** | **23.0540 μs** | **498.0469** | **498.0469** | **498.0469** | **2238.97 KB** |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.WeightedLeastSquaresBenchmarks-report-github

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

| Method       | SampleSize | Mean          | Error         | StdDev      | Ratio | RatioSD | Gen0      | Gen1      | Gen2      | Allocated   | Alloc Ratio |
|------------- |----------- |--------------:|--------------:|------------:|------:|--------:|----------:|----------:|----------:|------------:|------------:|
| **Lodestar_Wls** | **200**        |     **26.273 μs** |      **9.477 μs** |   **0.5195 μs** |  **1.00** |    **0.02** |    **0.2136** |         **-** |         **-** |     **3.49 KB** |        **1.00** |
| MathNet_Wls  | 200        |      9.280 μs |      5.440 μs |   0.2982 μs |  0.35 |    0.01 |    3.7079 |    0.1831 |         - |    58.29 KB |       16.69 |
|              |            |               |               |             |       |         |           |           |           |             |             |
| **Lodestar_Wls** | **2000**       |     **78.804 μs** |     **10.953 μs** |   **0.6004 μs** |  **1.00** |    **0.01** |    **0.9766** |         **-** |         **-** |    **17.55 KB** |        **1.00** |
| MathNet_Wls  | 2000       |     47.435 μs |     11.436 μs |   0.6268 μs |  0.60 |    0.01 |   33.2031 |   13.5498 |         - |   508.38 KB |       28.96 |
|              |            |               |               |             |       |         |           |           |           |             |             |
| **Lodestar_Wls** | **20000**      |    **535.076 μs** |     **36.694 μs** |   **2.0113 μs** |  **1.00** |    **0.00** |   **46.8750** |   **46.8750** |   **46.8750** |   **158.57 KB** |        **1.00** |
| MathNet_Wls  | 20000      |    935.011 μs |    882.212 μs |  48.3570 μs |  1.75 |    0.08 | 1009.7656 | 1007.8125 | 1007.8125 |  5025.54 KB |       31.69 |
|              |            |               |               |             |       |         |           |           |           |             |             |
| **Lodestar_Wls** | **200000**     |  **5,373.200 μs** |  **1,369.549 μs** |  **75.0696 μs** |  **1.00** |    **0.02** |  **117.1875** |  **117.1875** |  **117.1875** |  **1564.97 KB** |        **1.00** |
| MathNet_Wls  | 200000     | 11,823.308 μs | 16,444.494 μs | 901.3782 μs |  2.20 |    0.15 |  750.0000 |  750.0000 |  750.0000 | 50022.75 KB |       31.96 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Survival.Benchmarks.CoxBenchmarks-report-github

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

| Method | SampleSize | Covariates | Mean        | Error     | StdDev   | Gen0     | Gen1     | Gen2     | Allocated  |
|------- |----------- |----------- |------------:|----------:|---------:|---------:|---------:|---------:|-----------:|
| **Fit**    | **1000**       | **2**          |    **337.9 μs** |   **5.20 μs** |  **0.28 μs** |   **1.4648** |        **-** |        **-** |  **140.32 KB** |
| **Fit**    | **1000**       | **8**          |  **1,428.3 μs** |  **18.00 μs** |  **0.99 μs** |   **1.9531** |        **-** |        **-** |  **201.32 KB** |
| **Fit**    | **10000**      | **2**          |  **3,981.7 μs** | **200.77 μs** | **11.01 μs** | **164.0625** | **164.0625** | **164.0625** | **1248.62 KB** |
| **Fit**    | **10000**      | **8**          | **12,712.5 μs** | **737.26 μs** | **40.41 μs** | **250.0000** | **250.0000** | **250.0000** | **1738.11 KB** |

<!-- markdownlint-enable MD060 -->

### Lodestar.Survival.Benchmarks.SurvivalBenchmarks-report-github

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

### Lodestar.Text.Benchmarks.AddedTokenScanBenchmarks-report-github

_As of 2026-11-17, measured at commit `e501d10d5f1f806836c305d556184ea4d8a7e60a`._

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

| Method                  | Mean      | Error     | StdDev   | Gen0      | Allocated |
|------------------------ |----------:|----------:|---------:|----------:|----------:|
| ChatTemplate            | 106.50 ms |  7.186 ms | 0.394 ms | 1200.0000 |   33.3 MB |
| ProseWithoutAddedTokens |  93.30 ms | 48.844 ms | 2.677 ms | 1166.6667 |  28.47 MB |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.AgglomerativeIncumbentBenchmarks-report-github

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

| Method                 | Rows | Method   | Mean           | Error         | StdDev       | Ratio  | RatioSD | Gen0       | Gen1       | Gen2      | Allocated    | Alloc Ratio |
|----------------------- |----- |--------- |---------------:|--------------:|-------------:|-------:|--------:|-----------:|-----------:|----------:|-------------:|------------:|
| **Lodestar_Fit**           | **500**  | **average**  |     **1,084.4 μs** |     **169.35 μs** |      **9.28 μs** |   **1.00** |    **0.01** |   **248.0469** |   **248.0469** |  **248.0469** |   **1022.55 KB** |        **1.00** |
| Aglomera_GetClustering | 500  | average  |    54,513.1 μs |   5,821.97 μs |    319.12 μs |  50.27 |    0.45 |  3909.0909 |  1636.3636 | 1000.0000 |  59881.23 KB |       58.56 |
|                        |      |          |                |               |              |        |         |            |            |           |              |             |
| **Lodestar_Fit**           | **500**  | **complete** |     **1,037.3 μs** |     **258.13 μs** |     **14.15 μs** |   **1.00** |    **0.02** |   **248.0469** |   **248.0469** |  **248.0469** |    **1022.4 KB** |        **1.00** |
| Aglomera_GetClustering | 500  | complete |    51,581.8 μs |   5,009.15 μs |    274.57 μs |  49.73 |    0.63 |  5090.9091 |  1818.1818 |  818.1818 |  83111.61 KB |       81.29 |
|                        |      |          |                |               |              |        |         |            |            |           |              |             |
| **Lodestar_Fit**           | **500**  | **single**   |       **420.7 μs** |      **41.18 μs** |      **2.26 μs** |   **1.00** |    **0.01** |     **1.4648** |          **-** |         **-** |     **30.34 KB** |        **1.00** |
| Aglomera_GetClustering | 500  | single   |    73,742.1 μs |  14,921.02 μs |    817.87 μs | 175.29 |    1.87 |  4857.1429 |  1857.1429 |  857.1429 |  81289.95 KB |    2,678.88 |
|                        |      |          |                |               |              |        |         |            |            |           |              |             |
| **Lodestar_Fit**           | **500**  | **ward**     |     **1,367.3 μs** |     **222.90 μs** |     **12.22 μs** |   **1.00** |    **0.01** |   **248.0469** |   **248.0469** |  **248.0469** |    **1022.4 KB** |        **1.00** |
| Aglomera_GetClustering | 500  | ward     |    38,024.5 μs |   6,744.65 μs |    369.70 μs |  27.81 |    0.32 |  3923.0769 |  1846.1538 |  923.0769 |  64191.22 KB |       62.78 |
|                        |      |          |                |               |              |        |         |            |            |           |              |             |
| **Lodestar_Fit**           | **1500** | **average**  |     **8,595.1 μs** |     **392.14 μs** |     **21.49 μs** |   **1.00** |    **0.00** |   **500.0000** |   **500.0000** |  **500.0000** |   **8925.14 KB** |        **1.00** |
| Aglomera_GetClustering | 1500 | average  |   811,529.0 μs | 109,766.41 μs |  6,016.67 μs |  94.42 |    0.64 | 35000.0000 | 10000.0000 | 4000.0000 | 537148.63 KB |       60.18 |
|                        |      |          |                |               |              |        |         |            |            |           |              |             |
| **Lodestar_Fit**           | **1500** | **complete** |     **7,631.2 μs** |   **1,562.83 μs** |     **85.66 μs** |   **1.00** |    **0.01** |   **507.8125** |   **500.0000** |  **500.0000** |   **8924.99 KB** |        **1.00** |
| Aglomera_GetClustering | 1500 | complete | 1,033,393.3 μs | 178,832.06 μs |  9,802.39 μs | 135.43 |    1.73 | 48000.0000 | 12000.0000 | 4000.0000 | 747352.89 KB |       83.74 |
|                        |      |          |                |               |              |        |         |            |            |           |              |             |
| **Lodestar_Fit**           | **1500** | **single**   |     **3,440.1 μs** |   **1,468.70 μs** |     **80.50 μs** |   **1.00** |    **0.03** |     **3.9063** |          **-** |         **-** |     **89.92 KB** |        **1.00** |
| Aglomera_GetClustering | 1500 | single   | 1,693,263.9 μs | 118,778.35 μs |  6,510.64 μs | 492.39 |   10.23 | 47000.0000 | 12000.0000 | 4000.0000 | 732681.12 KB |    8,148.33 |
|                        |      |          |                |               |              |        |         |            |            |           |              |             |
| **Lodestar_Fit**           | **1500** | **ward**     |    **11,060.5 μs** |   **2,059.17 μs** |    **112.87 μs** |   **1.00** |    **0.01** |   **500.0000** |   **500.0000** |  **500.0000** |      **8925 KB** |        **1.00** |
| Aglomera_GetClustering | 1500 | ward     |   893,711.5 μs | 362,771.79 μs | 19,884.75 μs |  80.81 |    1.71 | 38000.0000 | 11000.0000 | 4000.0000 | 573623.49 KB |       64.27 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.ArtifactLoadOnlyBenchmarks-report-github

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

| Method           | Mean     | Error     | StdDev   | Gen0      | Gen1      | Gen2     | Allocated |
|----------------- |---------:|----------:|---------:|----------:|----------:|---------:|----------:|
| CountLoadAsync2M | 14.88 ms |  3.464 ms | 0.190 ms |  750.0000 |  687.5000 | 343.7500 |  21.53 MB |
| CountLoadAsync4M | 29.17 ms |  5.698 ms | 0.312 ms | 1437.5000 | 1406.2500 | 656.2500 |  43.93 MB |
| CountLoad4M      | 29.63 ms | 10.224 ms | 0.560 ms | 1468.7500 | 1406.2500 | 656.2500 |  43.92 MB |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.ArtifactTimeBenchmarks-report-github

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

| Method                | Mean          | Error         | StdDev     | Gen0      | Gen1      | Gen2     | Allocated   |
|---------------------- |--------------:|--------------:|-----------:|----------:|----------:|---------:|------------:|
| CountFitLongDocuments | 101,204.02 μs | 16,176.882 μs | 886.709 μs |  200.0000 |  200.0000 | 200.0000 | 54334.54 KB |
| CountSave240K         |     215.21 μs |     63.777 μs |   3.496 μs |    9.5215 |    3.1738 |   2.9297 |   504.66 KB |
| CountSaveAsync240K    |     242.81 μs |     86.458 μs |   4.739 μs |   10.2539 |    3.9063 |   3.9063 |   739.44 KB |
| TfidfSave45K          |      25.17 μs |      7.591 μs |   0.416 μs |    8.3618 |    1.6479 |        - |   137.13 KB |
| TfidfSaveAsync45K     |      25.82 μs |      2.047 μs |   0.112 μs |   11.1084 |         - |        - |   181.88 KB |
| IndexSave942K         |     132.88 μs |     69.240 μs |   3.795 μs |    7.5684 |    1.4648 |   0.9766 |    243.5 KB |
| IndexSaveAsync942K    |     133.63 μs |     32.340 μs |   1.773 μs |    7.8125 |    0.9766 |   0.9766 |   243.62 KB |
| CountLoadAsync2M      |  15,536.46 μs | 13,277.638 μs | 727.792 μs |  593.7500 |  562.5000 | 187.5000 | 22048.92 KB |
| CountLoadAsync4M      |  30,716.22 μs |  9,485.626 μs | 519.939 μs | 1187.5000 | 1125.0000 | 375.0000 | 44983.99 KB |
| CountLoad4M           |  31,314.44 μs | 14,425.882 μs | 790.731 μs | 1187.5000 | 1125.0000 | 375.0000 | 44977.32 KB |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.AsyncArtifactBenchmarks-report-github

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

| Method                 | Mean          | Error         | StdDev      | Gen0      | Gen1      | Gen2     | Allocated   |
|----------------------- |--------------:|--------------:|------------:|----------:|----------:|---------:|------------:|
| TfidfSaveAsyncSmall    |      8.802 μs |     6.5452 μs |   0.3588 μs |    1.6785 |    0.0916 |        - |    27.43 KB |
| CountSaveAsyncWide     |    269.590 μs |   204.3681 μs |  11.2021 μs |   35.6445 |   29.2969 |  29.2969 |   740.12 KB |
| HashingLoadUndeclared  |      2.638 μs |     0.3035 μs |   0.0166 μs |    5.1003 |         - |        - |    83.87 KB |
| TfidfLoadUndeclared    |     15.436 μs |     8.6635 μs |   0.4749 μs |    7.4310 |    0.8240 |        - |   121.83 KB |
| CountLoadUndeclared24K |     70.024 μs |     4.8472 μs |   0.2657 μs |   16.1133 |    3.1738 |        - |   264.67 KB |
| CountLoadUndeclared78K |    501.007 μs |   137.7825 μs |   7.5523 μs |   39.0625 |   37.1094 |   9.7656 |   656.33 KB |
| CountLoadUndeclared1M  |  6,179.326 μs | 1,762.4658 μs |  96.6067 μs |  554.6875 |  546.8750 | 335.9375 | 10793.97 KB |
| CountSaveAsync1M       |  1,156.638 μs | 1,287.6798 μs |  70.5821 μs |  111.3281 |  103.5156 | 103.5156 |  3162.08 KB |
| IndexSaveAsyncLongHead |  1,759.850 μs |   737.8120 μs |  40.4420 μs |   95.7031 |   89.8438 |  89.8438 |  2124.37 KB |
| CountLoadUndeclared2M  | 11,130.812 μs | 2,408.9729 μs | 132.0439 μs | 1046.8750 | 1031.2500 | 625.0000 | 22045.14 KB |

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

_As of 2026-11-17, measured at commit `e501d10d5f1f806836c305d556184ea4d8a7e60a`._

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

| Method | Text     | Lowercase | Mean     | Error     | StdDev   | Gen0      | Allocated |
|------- |--------- |---------- |---------:|----------:|---------:|----------:|----------:|
| **Encode** | **Ascii**    | **False**     | **36.81 ms** |  **1.601 ms** | **0.088 ms** |  **428.5714** |   **11.7 MB** |
| **Encode** | **Ascii**    | **True**      | **40.06 ms** |  **0.466 ms** | **0.026 ms** |  **461.5385** |   **11.7 MB** |
| **Encode** | **Accented** | **False**     | **35.76 ms** |  **2.756 ms** | **0.151 ms** |  **466.6667** |  **11.69 MB** |
| **Encode** | **Accented** | **True**      | **49.84 ms** |  **3.674 ms** | **0.201 ms** |  **800.0000** |  **20.38 MB** |
| **Encode** | **Cjk**      | **False**     | **40.49 ms** |  **7.814 ms** | **0.428 ms** |  **846.1538** |  **21.55 MB** |
| **Encode** | **Cjk**      | **True**      | **54.49 ms** | **11.623 ms** | **0.637 ms** | **1000.0000** |  **24.48 MB** |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.BkTreeBenchmarks-report-github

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

| Method             | Radius | Shape     | Mean      | Error      | StdDev   | Ratio | RatioSD | Gen0     | Allocated  | Alloc Ratio |
|------------------- |------- |---------- |----------:|-----------:|---------:|------:|--------:|---------:|-----------:|------------:|
| **LengthFilteredScan** | **1**      | **clustered** |  **93.02 ms** |  **18.851 ms** | **1.033 ms** |  **1.00** |    **0.01** |        **-** |   **27.11 KB** |        **1.00** |
| TreeWithinDistance | 1      | clustered |  45.43 ms |  10.302 ms | 0.565 ms |  0.49 |    0.01 |        - |  103.61 KB |        3.82 |
|                    |        |           |           |            |          |       |         |          |            |             |
| **LengthFilteredScan** | **1**      | **uniform**   | **101.55 ms** |   **5.975 ms** | **0.327 ms** |  **1.00** |    **0.00** |        **-** |   **23.72 KB** |        **1.00** |
| TreeWithinDistance | 1      | uniform   |  42.43 ms |   4.973 ms | 0.273 ms |  0.42 |    0.00 |        - |  116.42 KB |        4.91 |
|                    |        |           |           |            |          |       |         |          |            |             |
| **LengthFilteredScan** | **2**      | **clustered** | **146.16 ms** |  **62.876 ms** | **3.446 ms** |  **1.00** |    **0.03** |        **-** |   **103.3 KB** |        **1.00** |
| TreeWithinDistance | 2      | clustered | 174.93 ms |  24.505 ms | 1.343 ms |  1.20 |    0.03 |        - |     259 KB |        2.51 |
|                    |        |           |           |            |          |       |         |          |            |             |
| **LengthFilteredScan** | **2**      | **uniform**   | **142.25 ms** |  **72.749 ms** | **3.988 ms** |  **1.00** |    **0.03** |        **-** |   **54.51 KB** |        **1.00** |
| TreeWithinDistance | 2      | uniform   | 150.04 ms |  21.702 ms | 1.190 ms |  1.06 |    0.03 |        - |  192.66 KB |        3.53 |
|                    |        |           |           |            |          |       |         |          |            |             |
| **LengthFilteredScan** | **3**      | **clustered** | **171.96 ms** |  **35.073 ms** | **1.922 ms** |  **1.00** |    **0.01** |        **-** |  **949.61 KB** |        **1.00** |
| TreeWithinDistance | 3      | clustered | 232.27 ms |  66.527 ms | 3.647 ms |  1.35 |    0.02 |        - |  1365.4 KB |        1.44 |
|                    |        |           |           |            |          |       |         |          |            |             |
| **LengthFilteredScan** | **3**      | **uniform**   | **172.16 ms** |  **22.024 ms** | **1.207 ms** |  **1.00** |    **0.01** |        **-** |  **741.28 KB** |        **1.00** |
| TreeWithinDistance | 3      | uniform   | 212.23 ms |   6.260 ms | 0.343 ms |  1.23 |    0.01 |        - | 1152.67 KB |        1.55 |
|                    |        |           |           |            |          |       |         |          |            |             |
| **LengthFilteredScan** | **4**      | **clustered** | **196.72 ms** |   **9.302 ms** | **0.510 ms** |  **1.00** |    **0.00** |        **-** | **5113.28 KB** |        **1.00** |
| TreeWithinDistance | 4      | clustered | 269.32 ms |  14.851 ms | 0.814 ms |  1.37 |    0.00 |        - | 7215.35 KB |        1.41 |
|                    |        |           |           |            |          |       |         |          |            |             |
| **LengthFilteredScan** | **4**      | **uniform**   | **205.76 ms** | **136.490 ms** | **7.481 ms** |  **1.00** |    **0.04** | **333.3333** | **5513.85 KB** |        **1.00** |
| TreeWithinDistance | 4      | uniform   | 278.37 ms | 121.408 ms | 6.655 ms |  1.35 |    0.05 |        - | 7963.65 KB |        1.44 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.BkTreeNearestBenchmarks-report-github

_As of 2026-11-17, measured at commit `e501d10d5f1f806836c305d556184ea4d8a7e60a`._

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

| Method      | Count | Mean      | Error     | StdDev   | Ratio | RatioSD | Gen0      | Gen1      | Gen2      | Allocated   | Alloc Ratio |
|------------ |------ |----------:|----------:|---------:|------:|--------:|----------:|----------:|----------:|------------:|------------:|
| **FullScan**    | **10**    |  **82.95 ms** |  **10.87 ms** | **0.596 ms** |  **1.00** |    **0.01** | **1833.3333** | **1833.3333** | **1833.3333** |   **9388.6 KB** |       **1.000** |
| TreeNearest | 10    |  65.20 ms | 102.10 ms | 5.596 ms |  0.79 |    0.06 |         - |         - |         - |    29.72 KB |       0.003 |
|             |       |           |           |          |       |         |           |           |           |             |             |
| **FullScan**    | **2000**  |  **85.18 ms** |  **13.21 ms** | **0.724 ms** |  **1.00** |    **0.01** | **1833.3333** | **1833.3333** | **1833.3333** | **10007.94 KB** |        **1.00** |
| TreeNearest | 2000  | 102.66 ms |  47.17 ms | 2.586 ms |  1.21 |    0.03 |         - |         - |         - |  1273.62 KB |        0.13 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.BlockedTableBenchmarks-report-github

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

| Method | length | Mean          | Error         | StdDev       | Allocated |
|------- |------- |--------------:|--------------:|-------------:|----------:|
| **Latin**  | **1000**   |      **27.26 μs** |      **2.090 μs** |     **0.115 μs** |         **-** |
| Cjk    | 1000   |      34.37 μs |     16.491 μs |     0.904 μs |         - |
| **Latin**  | **10000**  |   **2,542.89 μs** |     **89.058 μs** |     **4.882 μs** |         **-** |
| Cjk    | 10000  |   3,879.97 μs |    390.088 μs |    21.382 μs |         - |
| **Latin**  | **65536**  | **119,838.25 μs** | **35,789.035 μs** | **1,961.718 μs** |         **-** |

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

| Method     | Alphabet | Mean      | Error     | StdDev    | Allocated |
|----------- |--------- |----------:|----------:|----------:|----------:|
| **DpGroup**    | **cjk**      |  **9.734 μs** |  **1.301 μs** | **0.0713 μs** |         **-** |
| MyersGroup | cjk      | 90.180 μs | 41.734 μs | 2.2876 μs |         - |
| **DpGroup**    | **latin**    |  **5.403 μs** |  **1.847 μs** | **0.1013 μs** |         **-** |
| MyersGroup | latin    | 72.306 μs | 20.759 μs | 1.1379 μs |         - |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.CdistCutoffBenchmarks-report-github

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

| Method                   | Cutoff | Widths | Mean      | Error     | StdDev   | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|------------------------- |------- |------- |----------:|----------:|---------:|------:|--------:|-------:|----------:|------------:|
| **Lodestar_Cdist_Bounded**   | **0**      | **False**  | **170.74 μs** | **21.368 μs** | **1.171 μs** |  **1.00** |    **0.01** | **1.9531** |  **32.02 KB** |        **1.00** |
| Lodestar_Cdist_EveryPair | 0      | False  | 167.71 μs | 34.696 μs | 1.902 μs |  0.98 |    0.01 | 1.9531 |  32.02 KB |        1.00 |
|                          |        |        |           |           |          |       |         |        |           |             |
| **Lodestar_Cdist_Bounded**   | **0**      | **True**   | **184.39 μs** | **19.646 μs** | **1.077 μs** |  **1.00** |    **0.01** | **1.9531** |  **32.02 KB** |        **1.00** |
| Lodestar_Cdist_EveryPair | 0      | True   | 171.65 μs | 42.026 μs | 2.304 μs |  0.93 |    0.01 | 1.9531 |  32.02 KB |        1.00 |
|                          |        |        |           |           |          |       |         |        |           |             |
| **Lodestar_Cdist_Bounded**   | **60**     | **False**  | **166.26 μs** | **32.274 μs** | **1.769 μs** |  **1.00** |    **0.01** | **1.9531** |  **32.02 KB** |        **1.00** |
| Lodestar_Cdist_EveryPair | 60     | False  | 159.55 μs | 11.099 μs | 0.608 μs |  0.96 |    0.01 | 1.9531 |  32.02 KB |        1.00 |
|                          |        |        |           |           |          |       |         |        |           |             |
| **Lodestar_Cdist_Bounded**   | **60**     | **True**   | **145.14 μs** | **32.794 μs** | **1.798 μs** |  **1.00** |    **0.02** | **1.9531** |  **32.02 KB** |        **1.00** |
| Lodestar_Cdist_EveryPair | 60     | True   | 171.63 μs | 20.722 μs | 1.136 μs |  1.18 |    0.01 | 1.9531 |  32.02 KB |        1.00 |
|                          |        |        |           |           |          |       |         |        |           |             |
| **Lodestar_Cdist_Bounded**   | **80**     | **False**  | **160.18 μs** |  **5.989 μs** | **0.328 μs** |  **1.00** |    **0.00** | **1.9531** |  **32.02 KB** |        **1.00** |
| Lodestar_Cdist_EveryPair | 80     | False  | 157.25 μs | 22.408 μs | 1.228 μs |  0.98 |    0.01 | 1.9531 |  32.02 KB |        1.00 |
|                          |        |        |           |           |          |       |         |        |           |             |
| **Lodestar_Cdist_Bounded**   | **80**     | **True**   |  **82.69 μs** |  **5.767 μs** | **0.316 μs** |  **1.00** |    **0.00** | **1.9531** |  **32.02 KB** |        **1.00** |
| Lodestar_Cdist_EveryPair | 80     | True   | 175.81 μs | 72.840 μs | 3.993 μs |  2.13 |    0.04 | 1.9531 |  32.02 KB |        1.00 |
|                          |        |        |           |           |          |       |         |        |           |             |
| **Lodestar_Cdist_Bounded**   | **90**     | **False**  | **119.13 μs** | **31.462 μs** | **1.725 μs** |  **1.00** |    **0.02** | **1.9531** |  **32.02 KB** |        **1.00** |
| Lodestar_Cdist_EveryPair | 90     | False  | 155.61 μs | 14.812 μs | 0.812 μs |  1.31 |    0.02 | 1.9531 |  32.02 KB |        1.00 |
|                          |        |        |           |           |          |       |         |        |           |             |
| **Lodestar_Cdist_Bounded**   | **90**     | **True**   |  **46.67 μs** | **11.956 μs** | **0.655 μs** |  **1.00** |    **0.02** | **1.9531** |  **32.02 KB** |        **1.00** |
| Lodestar_Cdist_EveryPair | 90     | True   | 174.81 μs | 81.698 μs | 4.478 μs |  3.75 |    0.09 | 1.9531 |  32.02 KB |        1.00 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.CdistIncumbentBenchmarks-report-github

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

| Method                        | Size | Mean        | Error     | StdDev    | Ratio | RatioSD | Gen0     | Gen1    | Gen2    | Allocated  | Alloc Ratio |
|------------------------------ |----- |------------:|----------:|----------:|------:|--------:|---------:|--------:|--------:|-----------:|------------:|
| **Lodestar_Cdist**                | **50**   |    **95.89 μs** |  **10.08 μs** |  **0.552 μs** |  **1.00** |    **0.01** |   **1.0986** |       **-** |       **-** |   **19.55 KB** |        **1.00** |
| Lodestar_HandWrittenLoop      | 50   |    87.85 μs |  14.90 μs |  0.817 μs |  0.92 |    0.01 |   1.0986 |       - |       - |   19.55 KB |        1.00 |
| FuzzySharp_ExtractAllPerQuery | 50   |   236.13 μs |  25.83 μs |  1.416 μs |  2.46 |    0.02 |  18.0664 |       - |       - |  301.95 KB |       15.44 |
|                               |      |             |           |           |       |         |          |         |         |            |             |
| **Lodestar_Cdist**                | **200**  | **1,981.84 μs** | **198.81 μs** | **10.898 μs** |  **1.00** |    **0.01** |  **97.6563** | **97.6563** | **97.6563** |  **312.62 KB** |        **1.00** |
| Lodestar_HandWrittenLoop      | 200  | 2,046.60 μs | 458.81 μs | 25.149 μs |  1.03 |    0.01 |  97.6563 | 97.6563 | 97.6563 |  312.62 KB |        1.00 |
| FuzzySharp_ExtractAllPerQuery | 200  | 3,944.39 μs |  88.74 μs |  4.864 μs |  1.99 |    0.01 | 289.0625 |       - |       - | 4723.45 KB |       15.11 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.ClassificationReportBenchmarks-report-github

_As of 2026-11-17, measured at commit `e501d10d5f1f806836c305d556184ea4d8a7e60a`._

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

| Method | Classes | Mean         | Error        | StdDev      | Gen0   | Gen1   | Allocated |
|------- |-------- |-------------:|-------------:|------------:|-------:|-------:|----------:|
| **Report** | **10**      |     **562.4 ns** |      **6.75 ns** |     **0.37 ns** | **0.0677** |      **-** |   **1.66 KB** |
| **Report** | **1000**    | **358,244.3 ns** | **28,614.29 ns** | **1,568.45 ns** | **4.8828** | **0.9766** | **121.55 KB** |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.ClassifierCurveBenchmarks-report-github

_As of 2026-11-17, measured at commit `e501d10d5f1f806836c305d556184ea4d8a7e60a`._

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

| Method          | Samples | Mean     | Error    | StdDev  | Gen0     | Gen1     | Gen2     | Allocated |
|---------------- |-------- |---------:|---------:|--------:|---------:|---------:|---------:|----------:|
| Roc             | 1000000 | 127.6 ms | 12.28 ms | 0.67 ms | 750.0000 | 750.0000 | 750.0000 |  53.79 MB |
| PrecisionRecall | 1000000 | 117.2 ms | 11.91 ms | 0.65 ms | 800.0000 | 800.0000 | 800.0000 |  68.66 MB |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.ClusteringAgreementBenchmarks-report-github

_As of 2026-11-19, measured at commit `9336c7aaf27dfc658cb7d852f6b6e5d7d7b89264`._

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

| Method                         | Samples | Clusters | Mean       | Error      | StdDev    | Gen0     | Gen1     | Gen2     | Allocated  |
|------------------------------- |-------- |--------- |-----------:|-----------:|----------:|---------:|---------:|---------:|-----------:|
| **AdjustedRandScore**              | **100000**  | **10**       |   **2.151 ms** |  **0.0718 ms** | **0.0039 ms** |        **-** |        **-** |        **-** |   **12.07 KB** |
| MutualInformationScore         | 100000  | 10       |   2.174 ms |  0.4616 ms | 0.0253 ms |        - |        - |        - |   12.07 KB |
| AdjustedMutualInformationScore | 100000  | 10       |  20.536 ms |  0.7474 ms | 0.0410 ms | 218.7500 | 218.7500 | 218.7500 | 1031.09 KB |
| **AdjustedRandScore**              | **100000**  | **100**      |   **3.009 ms** |  **1.1113 ms** | **0.0609 ms** | **210.9375** | **199.2188** | **199.2188** |  **937.61 KB** |
| MutualInformationScore         | 100000  | 100      |   3.244 ms |  0.6584 ms | 0.0361 ms | 187.5000 | 187.5000 | 187.5000 |  937.61 KB |
| AdjustedMutualInformationScore | 100000  | 100      | 192.981 ms | 31.1314 ms | 1.7064 ms | 333.3333 | 333.3333 | 333.3333 | 1745.05 KB |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.DamerauLevenshteinBenchmarks-report-github

_As of 2026-11-19, measured at commit `9336c7aaf27dfc658cb7d852f6b6e5d7d7b89264`._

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

| Method              | Length | Mean            | Error           | StdDev        | Ratio | RatioSD | Gen0     | Gen1     | Gen2     | Allocated | Alloc Ratio |
|-------------------- |------- |----------------:|----------------:|--------------:|------:|--------:|---------:|---------:|---------:|----------:|------------:|
| **Lodestar**            | **12**     |        **871.6 ns** |       **215.99 ns** |      **11.84 ns** |  **1.00** |    **0.02** |   **0.0496** |        **-** |        **-** |     **840 B** |        **1.00** |
| F23StringSimilarity | 12     |      1,788.2 ns |        35.93 ns |       1.97 ns |  2.05 |    0.02 |   0.0896 |        - |        - |    1520 B |        1.81 |
|                     |        |                 |                 |               |       |         |          |          |          |           |             |
| **Lodestar**            | **120**    |     **68,075.3 ns** |     **6,336.81 ns** |     **347.34 ns** |  **1.00** |    **0.01** |   **0.1221** |        **-** |        **-** |    **2128 B** |        **1.00** |
| F23StringSimilarity | 120    |    153,059.4 ns |    16,123.66 ns |     883.79 ns |  2.25 |    0.01 |   3.4180 |        - |        - |   61064 B |       28.70 |
|                     |        |                 |                 |               |       |         |          |          |          |           |             |
| **Lodestar**            | **1000**   |  **4,322,355.7 ns** | **2,128,783.87 ns** | **116,685.83 ns** |  **1.00** |    **0.03** |        **-** |        **-** |        **-** |    **5656 B** |        **1.00** |
| F23StringSimilarity | 1000   | 12,247,365.2 ns |   630,251.87 ns |  34,546.23 ns |  2.83 |    0.07 | 984.3750 | 984.3750 | 984.3750 | 4018553 B |      710.49 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.DbscanDimensionBenchmarks-report-github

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

| Method       | Shape     | Mean        | Error      | StdDev   | Ratio | RatioSD | Gen0       | Gen1      | Gen2      | Allocated | Alloc Ratio |
|------------- |---------- |------------:|-----------:|---------:|------:|--------:|-----------:|----------:|----------:|----------:|------------:|
| **Lodestar_Fit** | **10000x8x8** |   **105.94 ms** |  **33.428 ms** | **1.832 ms** |  **1.00** |    **0.02** |  **1800.0000** | **1800.0000** | **1800.0000** |  **29.42 MB** |        **1.00** |
| NumFlat_Fit  | 10000x8x8 | 1,191.86 ms | 115.120 ms | 6.310 ms | 11.25 |    0.18 | 14000.0000 | 8000.0000 | 7000.0000 | 156.32 MB |        5.31 |
|              |           |             |            |          |       |         |            |           |           |           |             |
| **Lodestar_Fit** | **5000x16x8** |    **33.97 ms** |   **9.942 ms** | **0.545 ms** |  **1.00** |    **0.02** |  **1466.6667** | **1466.6667** | **1466.6667** |  **13.96 MB** |        **1.00** |
| NumFlat_Fit  | 5000x16x8 |   432.84 ms |   6.551 ms | 0.359 ms | 12.74 |    0.18 |  5000.0000 | 3000.0000 | 3000.0000 |  59.77 MB |        4.28 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.DbscanIncumbentBenchmarks-report-github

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

| Method                   | Shape      | Mean        | Error        | StdDev    | Ratio | RatioSD | Gen0       | Gen1       | Gen2       | Allocated | Alloc Ratio |
|------------------------- |----------- |------------:|-------------:|----------:|------:|--------:|-----------:|-----------:|-----------:|----------:|------------:|
| **Lodestar_Fit**             | **20000x2x10** |   **135.39 ms** |    **84.695 ms** |  **4.642 ms** |  **1.00** |    **0.04** |  **1000.0000** |  **1000.0000** |  **1000.0000** | **112.66 MB** |        **1.00** |
| NumFlat_Fit              | 20000x2x10 | 3,711.51 ms | 1,026.855 ms | 56.285 ms | 27.44 |    0.90 | 38000.0000 | 14000.0000 | 11000.0000 | 531.86 MB |        4.72 |
| Dbscan_CalculateClusters | 20000x2x10 | 2,143.80 ms |   346.785 ms | 19.008 ms | 15.85 |    0.49 | 22000.0000 | 12000.0000 | 10000.0000 |  372.1 MB |        3.30 |
|                          |            |             |              |           |       |         |            |            |            |           |             |
| **Lodestar_Fit**             | **5000x2x5**   |    **13.73 ms** |     **3.632 ms** |  **0.199 ms** |  **1.00** |    **0.02** |  **1312.5000** |  **1312.5000** |  **1312.5000** |  **14.16 MB** |        **1.00** |
| NumFlat_Fit              | 5000x2x5   |   254.26 ms |    19.535 ms |  1.071 ms | 18.52 |    0.24 |  5000.0000 |  3500.0000 |  3000.0000 |  66.59 MB |        4.70 |
| Dbscan_CalculateClusters | 5000x2x5   |   157.66 ms |    59.960 ms |  3.287 ms | 11.48 |    0.25 |  3750.0000 |  3750.0000 |  3750.0000 |   40.4 MB |        2.85 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.DecompositionBenchmarks-report-github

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

| Method                                    | Mean      | Error      | StdDev    | Ratio | RatioSD |
|------------------------------------------ |----------:|-----------:|----------:|------:|--------:|
| TruncatedSvd_Rank20                       |  7.803 ms |  1.1106 ms | 0.0609 ms |  1.00 |    0.01 |
| Nmf_Rank20                                | 58.844 ms | 15.5071 ms | 0.8500 ms |  7.54 |    0.11 |
| Nmf_Transform                             |  1.812 ms |  0.3344 ms | 0.0183 ms |  0.23 |    0.00 |
| MlNet_ProjectToPrincipalComponents_Rank20 | 11.865 ms |  0.8358 ms | 0.0458 ms |  1.52 |    0.01 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.DecompositionWidthBenchmarks-report-github

_As of 2026-11-17, measured at commit `e501d10d5f1f806836c305d556184ea4d8a7e60a`._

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

| Method                     | Columns | Mean         | Error         | StdDev      | Gen0      | Gen1      | Gen2      | Allocated    |
|--------------------------- |-------- |-------------:|--------------:|------------:|----------:|----------:|----------:|-------------:|
| **TruncatedSvd_Rank20**        | **500**     |  **24,248.8 μs** |   **1,505.38 μs** |    **82.52 μs** | **3000.0000** | **3000.0000** | **3000.0000** |  **11692.44 KB** |
| TruncatedSvd_Transform     | 500     |     585.8 μs |      50.71 μs |     2.78 μs |   90.8203 |   90.8203 |   90.8203 |    312.58 KB |
| Nmf_Frobenius_Rank20       | 500     | 212,129.2 μs |  56,488.38 μs | 3,096.32 μs | 4000.0000 | 4000.0000 | 4000.0000 |  18141.17 KB |
| Nmf_KullbackLeibler_Rank20 | 500     | 275,933.4 μs |  98,748.77 μs | 5,412.75 μs | 4000.0000 | 4000.0000 | 4000.0000 |  18596.18 KB |
| **TruncatedSvd_Rank20**        | **20000**   | **181,364.3 μs** |  **34,104.96 μs** | **1,869.41 μs** | **3333.3333** | **3333.3333** | **3333.3333** | **115064.01 KB** |
| TruncatedSvd_Transform     | 20000   |     969.6 μs |      82.99 μs |     4.55 μs |   39.0625 |   39.0625 |   39.0625 |    312.55 KB |
| Nmf_Frobenius_Rank20       | 20000   | 894,156.2 μs | 128,798.34 μs | 7,059.87 μs | 5000.0000 | 5000.0000 | 5000.0000 | 166225.79 KB |
| Nmf_KullbackLeibler_Rank20 | 20000   | 667,505.5 μs |  90,614.05 μs | 4,966.86 μs | 5000.0000 | 5000.0000 | 5000.0000 |  166680.8 KB |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.DoubleMetaphoneBenchmarks-report-github

_As of 2026-11-17, measured at commit `e501d10d5f1f806836c305d556184ea4d8a7e60a`._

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

| Method | Mean     | Error    | StdDev  | Gen0    | Allocated |
|------- |---------:|---------:|--------:|--------:|----------:|
| Encode | 299.2 μs | 20.26 μs | 1.11 μs | 19.5313 |  488.6 KB |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.EmbeddingSearchBenchmarks-report-github

_As of 2026-11-19, measured at commit `9336c7aaf27dfc658cb7d852f6b6e5d7d7b89264`._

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

| Method      | Count  | Mean       | Error    | StdDev  | Allocated |
|------------ |------- |-----------:|---------:|--------:|----------:|
| **SearchTop10** | **10000**  |   **522.3 μs** | **31.89 μs** | **1.75 μs** |   **1.63 KB** |
| **SearchTop10** | **100000** | **8,663.0 μs** | **87.87 μs** | **4.82 μs** |   **1.64 KB** |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.EmbeddingSearchHelpersBenchmarks-report-github

_As of 2026-11-17, measured at commit `e501d10d5f1f806836c305d556184ea4d8a7e60a`._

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

| Method              | Rows   | Mean      | Error     | StdDev    | Gen0     | Gen1     | Gen2     | Allocated   |
|-------------------- |------- |----------:|----------:|----------:|---------:|---------:|---------:|------------:|
| **FromBlockNormalized** | **1000**   |  **1.043 ms** | **0.1266 ms** | **0.0069 ms** | **248.0469** | **248.0469** | **248.0469** |  **1500.18 KB** |
| MmrSelect100        | 1000   |  9.061 ms | 1.3996 ms | 0.0767 ms |        - |        - |        - |    24.93 KB |
| **FromBlockNormalized** | **100000** | **90.417 ms** | **1.7650 ms** | **0.0967 ms** | **166.6667** | **166.6667** | **166.6667** | **150000.3 KB** |
| MmrSelect100        | 100000 |  8.963 ms | 0.0581 ms | 0.0032 ms |        - |        - |        - |    24.93 KB |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.EncoderIncumbentBenchmarks-report-github

_As of 2026-12-04, measured at commit `5542ac6947e0011e235671636556a9d30d2c86cb`._

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]     : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX-512F+CD+BW+DQ+VL+VBMI
  Job-ZIQTAV : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX-512F+CD+BW+DQ+VL+VBMI
  ShortRun   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX-512F+CD+BW+DQ+VL+VBMI

LaunchCount=1
```

<!-- markdownlint-disable MD060 -->

| Method                          | Job        | InvocationCount | IterationCount | RunStrategy | UnrollFactor | WarmupCount | RowCount | Mean         | Error        | StdDev      | Ratio | RatioSD | Gen0     | Gen1     | Gen2     | Allocated  | Alloc Ratio |
|-------------------------------- |----------- |---------------- |--------------- |------------ |------------- |------------ |--------- |-------------:|-------------:|------------:|------:|--------:|---------:|---------:|---------:|-----------:|------------:|
| **Lodestar_OneHot**                 | **Job-ZIQTAV** | **1**               | **20**             | **Throughput**  | **1**            | **5**           | **1000**     |   **147.089 μs** |    **16.624 μs** |  **18.4771 μs** |  **1.01** |    **0.17** |        **-** |        **-** |        **-** |   **166.8 KB** |        **1.00** |
| Lodestar_Ordinal                | Job-ZIQTAV | 1               | 20             | Throughput  | 1            | 5           | 1000     |   144.359 μs |    17.587 μs |  19.5478 μs |  1.00 |    0.17 |        - |        - |        - |   17.84 KB |        0.11 |
| Lodestar_Impute                 | Job-ZIQTAV | 1               | 20             | Throughput  | 1            | 5           | 1000     |    54.699 μs |     3.563 μs |   3.8127 μs |  0.38 |    0.05 |        - |        - |        - |   32.18 KB |        0.19 |
| MlNet_OneHotEncoding_Fit        | Job-ZIQTAV | 1               | 20             | Throughput  | 1            | 5           | 1000     |   178.188 μs |     9.807 μs |  10.9008 μs |  1.23 |    0.16 |        - |        - |        - |   34.19 KB |        0.20 |
| MlNet_OneHotEncoding_Read       | Job-ZIQTAV | 1               | 20             | Throughput  | 1            | 5           | 1000     |   809.305 μs |    31.312 μs |  32.1551 μs |  5.58 |    0.67 |        - |        - |        - |  340.48 KB |        2.04 |
| MlNet_ReplaceMissingValues_Read | Job-ZIQTAV | 1               | 20             | Throughput  | 1            | 5           | 1000     |   629.094 μs |    29.420 μs |  32.7005 μs |  4.34 |    0.54 |        - |        - |        - |  286.47 KB |        1.72 |
|                                 |            |                 |                |             |              |             |          |              |              |             |       |         |          |          |          |            |             |
| Lodestar_OneHot                 | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |   102.807 μs |    14.217 μs |   0.7793 μs |  1.00 |    0.01 |  49.9268 |  49.9268 |  49.9268 |  165.86 KB |        1.00 |
| Lodestar_Ordinal                | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |    34.790 μs |     3.837 μs |   0.2103 μs |  0.34 |    0.00 |   0.9766 |        - |        - |   16.91 KB |        0.10 |
| Lodestar_Impute                 | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |     7.966 μs |     2.433 μs |   0.1334 μs |  0.08 |    0.00 |   1.9073 |        - |        - |   31.42 KB |        0.19 |
| MlNet_OneHotEncoding_Fit        | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |   948.816 μs | 2,636.760 μs | 144.5297 μs |  9.23 |    1.22 | 118.1641 |   7.3242 |        - | 1938.37 KB |       11.69 |
| MlNet_OneHotEncoding_Read       | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |   602.835 μs |   359.454 μs |  19.7029 μs |  5.86 |    0.17 |  48.8281 |   7.8125 |        - |  793.75 KB |        4.79 |
| MlNet_ReplaceMissingValues_Read | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |   147.296 μs |     5.307 μs |   0.2909 μs |  1.43 |    0.01 |  19.0430 |  18.7988 |   0.4883 |  296.71 KB |        1.79 |
|                                 |            |                 |                |             |              |             |          |              |              |             |       |         |          |          |          |            |             |
| **Lodestar_OneHot**                 | **Job-ZIQTAV** | **1**               | **20**             | **Throughput**  | **1**            | **5**           | **20000**    | **3,620.843 μs** |    **22.208 μs** |  **25.5751 μs** |  **1.00** |    **0.01** |        **-** |        **-** |        **-** |  **3283.7 KB** |        **1.00** |
| Lodestar_Ordinal                | Job-ZIQTAV | 1               | 20             | Throughput  | 1            | 5           | 20000    | 2,694.221 μs |    22.027 μs |  24.4830 μs |  0.74 |    0.01 |        - |        - |        - |  314.43 KB |        0.10 |
| Lodestar_Impute                 | Job-ZIQTAV | 1               | 20             | Throughput  | 1            | 5           | 20000    |   416.512 μs |     7.199 μs |   8.0011 μs |  0.12 |    0.00 |        - |        - |        - |  625.65 KB |        0.19 |
| MlNet_OneHotEncoding_Fit        | Job-ZIQTAV | 1               | 20             | Throughput  | 1            | 5           | 20000    | 1,680.581 μs |    28.903 μs |  33.2842 μs |  0.46 |    0.01 |        - |        - |        - |   34.19 KB |        0.01 |
| MlNet_OneHotEncoding_Read       | Job-ZIQTAV | 1               | 20             | Throughput  | 1            | 5           | 20000    | 7,282.981 μs |   452.237 μs | 502.6603 μs |  2.01 |    0.14 |        - |        - |        - |  459.13 KB |        0.14 |
| MlNet_ReplaceMissingValues_Read | Job-ZIQTAV | 1               | 20             | Throughput  | 1            | 5           | 20000    | 6,035.078 μs |   832.468 μs | 925.2862 μs |  1.67 |    0.25 |        - |        - |        - |  438.71 KB |        0.13 |
|                                 |            |                 |                |             |              |             |          |              |              |             |       |         |          |          |          |            |             |
| Lodestar_OneHot                 | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    | 2,312.876 μs | 1,344.337 μs |  73.6877 μs |  1.00 |    0.04 | 992.1875 | 992.1875 | 992.1875 | 3291.47 KB |        1.00 |
| Lodestar_Ordinal                | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    | 2,022.983 μs |   148.614 μs |   8.1460 μs |  0.88 |    0.02 |  89.8438 |  89.8438 |  89.8438 |  314.45 KB |        0.10 |
| Lodestar_Impute                 | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |   213.554 μs |    11.618 μs |   0.6368 μs |  0.09 |    0.00 | 119.6289 | 119.6289 | 119.6289 |  626.08 KB |        0.19 |
| MlNet_OneHotEncoding_Fit        | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |   981.493 μs | 1,238.192 μs |  67.8695 μs |  0.42 |    0.03 |  59.5703 |   7.8125 |        - |  986.36 KB |        0.30 |
| MlNet_OneHotEncoding_Read       | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    | 2,358.364 μs | 1,137.939 μs |  62.3743 μs |  1.02 |    0.04 |  39.0625 |   7.8125 |        - |  684.05 KB |        0.21 |
| MlNet_ReplaceMissingValues_Read | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    | 1,418.681 μs |   150.081 μs |   8.2264 μs |  0.61 |    0.02 |  27.3438 |  13.6719 |        - |  450.33 KB |        0.14 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.FilteredVectorSearchBenchmarks-report-github

_As of 2026-11-19, measured at commit `9336c7aaf27dfc658cb7d852f6b6e5d7d7b89264`._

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

| Method          | Records | Mean        | Error       | StdDev    | Gen0   | Allocated  |
|---------------- |-------- |------------:|------------:|----------:|-------:|-----------:|
| **FilteredTop10**   | **10000**   |    **462.8 μs** |    **74.48 μs** |   **4.08 μs** |      **-** |    **7.17 KB** |
| Unfiltered      | 10000   |    602.1 μs |    53.62 μs |   2.94 μs |      - |    2.93 KB |
| HybridSelective | 10000   |    612.0 μs |    74.05 μs |   4.06 μs |      - |   15.11 KB |
| HybridBroad     | 10000   |  1,376.1 μs |   632.50 μs |  34.67 μs | 9.7656 |  342.49 KB |
| **FilteredTop10**   | **100000**  |  **9,152.8 μs** | **1,440.10 μs** |  **78.94 μs** |      **-** |    **7.19 KB** |
| Unfiltered      | 100000  |  8,977.5 μs |   837.91 μs |  45.93 μs |      - |    2.94 KB |
| HybridSelective | 100000  | 10,012.5 μs | 2,243.93 μs | 123.00 μs |      - |   15.15 KB |
| HybridBroad     | 100000  | 17,400.6 μs | 1,840.68 μs | 100.89 μs |      - | 3155.14 KB |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.FuzzBenchmarks-report-github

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

| Method         | Mean      | Error    | StdDev   | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|--------------- |----------:|---------:|---------:|------:|--------:|-------:|----------:|------------:|
| Ratio          |  60.33 ns | 14.45 ns | 0.792 ns |  1.00 |    0.02 |      - |         - |          NA |
| PartialRatio   | 427.23 ns | 41.49 ns | 2.274 ns |  7.08 |    0.09 |      - |         - |          NA |
| TokenSortRatio | 476.44 ns | 88.11 ns | 4.830 ns |  7.90 |    0.11 | 0.0668 |    1120 B |          NA |
| TokenSetRatio  | 521.66 ns | 63.68 ns | 3.491 ns |  8.65 |    0.11 | 0.0534 |     896 B |          NA |
| WRatio         | 693.22 ns | 61.92 ns | 3.394 ns | 11.49 |    0.14 | 0.0668 |    1120 B |          NA |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.FuzzCodePointBenchmarks-report-github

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

| Method                    | Mean               | Error              | StdDev          | Ratio  | RatioSD | Gen0    | Gen1    | Allocated | Alloc Ratio |
|-------------------------- |-------------------:|-------------------:|----------------:|-------:|--------:|--------:|--------:|----------:|------------:|
| Ratio_RepeatedEmoji       |  1,192,911.9040 ns |    285,340.0576 ns |  15,640.4515 ns |  1.000 |    0.02 |  7.8125 |       - |  160506 B |        1.00 |
| TokenSortRatio_EmojiWords |    319,653.0840 ns |     12,217.5099 ns |     669.6829 ns |  0.268 |    0.00 | 35.6445 | 13.6719 |  602664 B |        3.75 |
| WRatio_ProseAndOneEmoji   |    643,185.8213 ns |     28,453.1605 ns |   1,559.6137 ns |  0.539 |    0.01 | 42.9688 | 15.6250 |  720569 B |        4.49 |
| Ratio_DistinctAstral      | 50,310,742.9667 ns | 11,015,330.8963 ns | 603,787.4584 ns | 42.180 |    0.65 |       - |       - |  510776 B |        3.18 |
| WRatio_EmptyOperand       |          0.0104 ns |          0.0383 ns |       0.0021 ns |  0.000 |    0.00 |       - |       - |         - |        0.00 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.FuzzIncumbentBenchmarks-report-github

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

| Method     | Operation     | Mean        | Error      | StdDev    | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|----------- |-------------- |------------:|-----------:|----------:|------:|--------:|-------:|----------:|------------:|
| **Lodestar**   | **Ratio**         |    **62.63 ns** |   **9.792 ns** |  **0.537 ns** |  **1.00** |    **0.01** |      **-** |         **-** |          **NA** |
| FuzzySharp | Ratio         |   126.66 ns |  48.650 ns |  2.667 ns |  2.02 |    0.04 | 0.0048 |      80 B |          NA |
|            |               |             |            |           |       |         |        |           |             |
| **Lodestar**   | **PartialRatio**  |   **400.30 ns** | **110.546 ns** |  **6.059 ns** |  **1.00** |    **0.02** |      **-** |         **-** |          **NA** |
| FuzzySharp | PartialRatio  | 5,459.68 ns | 669.534 ns | 36.699 ns | 13.64 |    0.20 | 0.0076 |     160 B |          NA |
|            |               |             |            |           |       |         |        |           |             |
| **Lodestar**   | **TokenSetRatio** |   **525.80 ns** |  **53.927 ns** |  **2.956 ns** |  **1.00** |    **0.01** | **0.0534** |     **896 B** |        **1.00** |
| FuzzySharp | TokenSetRatio | 1,125.49 ns | 345.844 ns | 18.957 ns |  2.14 |    0.03 | 0.1144 |    1944 B |        2.17 |
|            |               |             |            |           |       |         |        |           |             |
| **Lodestar**   | **WRatio**        |   **670.80 ns** | **181.898 ns** |  **9.970 ns** |  **1.00** |    **0.02** | **0.0668** |    **1120 B** |        **1.00** |
| FuzzySharp | WRatio        | 2,828.29 ns | 780.921 ns | 42.805 ns |  4.22 |    0.08 | 0.1869 |    3128 B |        2.79 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.HouseholderQrBenchmarks-report-github

_As of 2026-11-17, measured at commit `e501d10d5f1f806836c305d556184ea4d8a7e60a`._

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

| Method      | Rows  | Mean      | Error     | StdDev    | Gen0     | Gen1     | Gen2     | Allocated |
|------------ |------ |----------:|----------:|----------:|---------:|---------:|---------:|----------:|
| **Householder** | **2000**  |  **1.730 ms** | **0.5257 ms** | **0.0288 ms** | **267.5781** | **257.8125** | **250.0000** |   **1.38 MB** |
| **Householder** | **20000** | **27.946 ms** | **0.8896 ms** | **0.0488 ms** | **968.7500** | **968.7500** | **968.7500** |  **13.74 MB** |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.IndelBenchmarks-report-github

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

| Method                     | Length | Mean        | Error      | StdDev    | Ratio | RatioSD | Allocated | Alloc Ratio |
|--------------------------- |------- |------------:|-----------:|----------:|------:|--------:|----------:|------------:|
| **Distance_Utf16**             | **8**      |    **14.28 ns** |   **2.544 ns** |  **0.139 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Distance_CodePoint         | 8      |    18.27 ns |   1.473 ns |  0.081 ns |  1.28 |    0.01 |         - |          NA |
| NormalizedSimilarity_Utf16 | 8      |    14.06 ns |   1.000 ns |  0.055 ns |  0.98 |    0.01 |         - |          NA |
| SubsequenceLength_Utf16    | 8      |    13.96 ns |   1.873 ns |  0.103 ns |  0.98 |    0.01 |         - |          NA |
|                            |        |             |            |           |       |         |           |             |
| **Distance_Utf16**             | **12**     |    **14.34 ns** |   **1.281 ns** |  **0.070 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Distance_CodePoint         | 12     |    18.76 ns |   1.038 ns |  0.057 ns |  1.31 |    0.01 |         - |          NA |
| NormalizedSimilarity_Utf16 | 12     |    14.66 ns |   1.320 ns |  0.072 ns |  1.02 |    0.01 |         - |          NA |
| SubsequenceLength_Utf16    | 12     |    14.44 ns |   1.426 ns |  0.078 ns |  1.01 |    0.01 |         - |          NA |
|                            |        |             |            |           |       |         |           |             |
| **Distance_Utf16**             | **16**     |    **15.82 ns** |   **8.666 ns** |  **0.475 ns** |  **1.00** |    **0.04** |         **-** |          **NA** |
| Distance_CodePoint         | 16     |    21.80 ns |   1.844 ns |  0.101 ns |  1.38 |    0.04 |         - |          NA |
| NormalizedSimilarity_Utf16 | 16     |    16.26 ns |   5.734 ns |  0.314 ns |  1.03 |    0.03 |         - |          NA |
| SubsequenceLength_Utf16    | 16     |    15.58 ns |   3.002 ns |  0.165 ns |  0.99 |    0.03 |         - |          NA |
|                            |        |             |            |           |       |         |           |             |
| **Distance_Utf16**             | **20**     |    **20.17 ns** |   **1.662 ns** |  **0.091 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Distance_CodePoint         | 20     |    23.00 ns |   0.628 ns |  0.034 ns |  1.14 |    0.00 |         - |          NA |
| NormalizedSimilarity_Utf16 | 20     |    21.61 ns |   6.635 ns |  0.364 ns |  1.07 |    0.02 |         - |          NA |
| SubsequenceLength_Utf16    | 20     |    19.99 ns |   2.163 ns |  0.119 ns |  0.99 |    0.01 |         - |          NA |
|                            |        |             |            |           |       |         |           |             |
| **Distance_Utf16**             | **24**     |    **31.28 ns** |   **8.847 ns** |  **0.485 ns** |  **1.00** |    **0.02** |         **-** |          **NA** |
| Distance_CodePoint         | 24     |    34.98 ns |   1.524 ns |  0.084 ns |  1.12 |    0.02 |         - |          NA |
| NormalizedSimilarity_Utf16 | 24     |    33.15 ns |   4.859 ns |  0.266 ns |  1.06 |    0.02 |         - |          NA |
| SubsequenceLength_Utf16    | 24     |    30.36 ns |   9.333 ns |  0.512 ns |  0.97 |    0.02 |         - |          NA |
|                            |        |             |            |           |       |         |           |             |
| **Distance_Utf16**             | **32**     |    **37.20 ns** |  **10.992 ns** |  **0.603 ns** |  **1.00** |    **0.02** |         **-** |          **NA** |
| Distance_CodePoint         | 32     |    41.02 ns |  19.223 ns |  1.054 ns |  1.10 |    0.03 |         - |          NA |
| NormalizedSimilarity_Utf16 | 32     |    38.54 ns |   5.239 ns |  0.287 ns |  1.04 |    0.02 |         - |          NA |
| SubsequenceLength_Utf16    | 32     |    36.06 ns |   1.446 ns |  0.079 ns |  0.97 |    0.01 |         - |          NA |
|                            |        |             |            |           |       |         |           |             |
| **Distance_Utf16**             | **128**    |   **241.03 ns** |   **7.761 ns** |  **0.425 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| Distance_CodePoint         | 128    |   247.67 ns |  87.151 ns |  4.777 ns |  1.03 |    0.02 |         - |          NA |
| NormalizedSimilarity_Utf16 | 128    |   241.09 ns |  57.710 ns |  3.163 ns |  1.00 |    0.01 |         - |          NA |
| SubsequenceLength_Utf16    | 128    |   247.32 ns |  79.378 ns |  4.351 ns |  1.03 |    0.02 |         - |          NA |
|                            |        |             |            |           |       |         |           |             |
| **Distance_Utf16**             | **512**    | **3,143.18 ns** | **234.741 ns** | **12.867 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Distance_CodePoint         | 512    | 3,017.70 ns | 498.849 ns | 27.344 ns |  0.96 |    0.01 |         - |          NA |
| NormalizedSimilarity_Utf16 | 512    | 3,081.36 ns | 123.767 ns |  6.784 ns |  0.98 |    0.00 |         - |          NA |
| SubsequenceLength_Utf16    | 512    | 3,026.09 ns | 979.959 ns | 53.715 ns |  0.96 |    0.02 |         - |          NA |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.IndelCodePointBenchmarks-report-github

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

| Method             | Length | Mean        | Error       | StdDev    | Ratio | RatioSD | Allocated | Alloc Ratio |
|------------------- |------- |------------:|------------:|----------:|------:|--------:|----------:|------------:|
| **Distance_CodePoint** | **20**     |    **217.9 ns** |    **50.15 ns** |   **2.75 ns** |  **1.00** |    **0.02** |         **-** |          **NA** |
| Distance_Utf16     | 20     |    101.2 ns |     9.71 ns |   0.53 ns |  0.46 |    0.01 |         - |          NA |
|                    |        |             |             |           |       |         |           |             |
| **Distance_CodePoint** | **128**    |  **1,336.3 ns** |   **820.47 ns** |  **44.97 ns** |  **1.00** |    **0.04** |         **-** |          **NA** |
| Distance_Utf16     | 128    |  1,830.1 ns |   625.63 ns |  34.29 ns |  1.37 |    0.05 |         - |          NA |
|                    |        |             |             |           |       |         |           |             |
| **Distance_CodePoint** | **512**    |  **7,848.5 ns** |   **528.57 ns** |  **28.97 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| Distance_Utf16     | 512    | 18,353.8 ns | 3,770.51 ns | 206.67 ns |  2.34 |    0.02 |         - |          NA |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.IndelPatternBenchmarks-report-github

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

| Method               | Corpus       | Length | Mean       | Error       | StdDev    | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|--------------------- |------------- |------- |-----------:|------------:|----------:|------:|--------:|-------:|----------:|------------:|
| **Lodestar_Pairwise**    | **beyondTable**  | **4**      | **3,737.0 ns** |   **767.22 ns** |  **42.05 ns** |  **1.00** |    **0.01** |      **-** |         **-** |          **NA** |
| Lodestar_HeldPattern | beyondTable  | 4      | 3,996.2 ns |   140.74 ns |   7.71 ns |  1.07 |    0.01 |      - |      40 B |          NA |
| FuzzySharp_PerText   | beyondTable  | 4      | 5,437.6 ns |   985.70 ns |  54.03 ns |  1.46 |    0.02 | 0.3052 |    5120 B |          NA |
|                      |              |        |            |             |           |       |         |        |           |             |
| **Lodestar_Pairwise**    | **beyondTable**  | **16**     | **4,544.8 ns** | **2,085.66 ns** | **114.32 ns** |  **1.00** |    **0.03** |      **-** |         **-** |          **NA** |
| Lodestar_HeldPattern | beyondTable  | 16     | 6,550.6 ns | 1,148.02 ns |  62.93 ns |  1.44 |    0.03 |      - |      40 B |          NA |
| FuzzySharp_PerText   | beyondTable  | 16     | 7,221.4 ns | 1,327.91 ns |  72.79 ns |  1.59 |    0.04 | 0.3052 |    5120 B |          NA |
|                      |              |        |            |             |           |       |         |        |           |             |
| **Lodestar_Pairwise**    | **beyondTable**  | **32**     | **5,978.3 ns** | **1,155.06 ns** |  **63.31 ns** |  **1.00** |    **0.01** |      **-** |         **-** |          **NA** |
| Lodestar_HeldPattern | beyondTable  | 32     | 7,735.1 ns |   431.28 ns |  23.64 ns |  1.29 |    0.01 |      - |      40 B |          NA |
| FuzzySharp_PerText   | beyondTable  | 32     | 9,675.5 ns | 4,793.73 ns | 262.76 ns |  1.62 |    0.04 | 0.3052 |    5120 B |          NA |
|                      |              |        |            |             |           |       |         |        |           |             |
| **Lodestar_Pairwise**    | **longAffix**    | **4**      | **2,529.1 ns** |   **327.62 ns** |  **17.96 ns** |  **1.00** |    **0.01** |      **-** |         **-** |          **NA** |
| Lodestar_HeldPattern | longAffix    | 4      | 2,800.1 ns | 1,573.59 ns |  86.25 ns |  1.11 |    0.03 |      - |      40 B |          NA |
| FuzzySharp_PerText   | longAffix    | 4      | 4,562.4 ns | 1,114.87 ns |  61.11 ns |  1.80 |    0.02 | 0.3052 |    5120 B |          NA |
|                      |              |        |            |             |           |       |         |        |           |             |
| **Lodestar_Pairwise**    | **longAffix**    | **16**     | **3,544.9 ns** | **1,855.08 ns** | **101.68 ns** |  **1.00** |    **0.03** |      **-** |         **-** |          **NA** |
| Lodestar_HeldPattern | longAffix    | 16     | 3,611.3 ns |   902.33 ns |  49.46 ns |  1.02 |    0.03 |      - |      40 B |          NA |
| FuzzySharp_PerText   | longAffix    | 16     | 6,101.3 ns |   857.29 ns |  46.99 ns |  1.72 |    0.04 | 0.3052 |    5120 B |          NA |
|                      |              |        |            |             |           |       |         |        |           |             |
| **Lodestar_Pairwise**    | **longAffix**    | **32**     | **4,826.0 ns** | **1,376.66 ns** |  **75.46 ns** |  **1.00** |    **0.02** |      **-** |         **-** |          **NA** |
| Lodestar_HeldPattern | longAffix    | 32     | 4,925.2 ns |   878.99 ns |  48.18 ns |  1.02 |    0.02 |      - |      40 B |          NA |
| FuzzySharp_PerText   | longAffix    | 32     | 8,452.6 ns | 2,926.09 ns | 160.39 ns |  1.75 |    0.04 | 0.3052 |    5120 B |          NA |
|                      |              |        |            |             |           |       |         |        |           |             |
| **Lodestar_Pairwise**    | **oneWordAffix** | **4**      | **1,933.3 ns** |   **761.36 ns** |  **41.73 ns** |  **1.00** |    **0.03** |      **-** |         **-** |          **NA** |
| Lodestar_HeldPattern | oneWordAffix | 4      | 2,638.1 ns |   293.67 ns |  16.10 ns |  1.36 |    0.03 |      - |      40 B |          NA |
| FuzzySharp_PerText   | oneWordAffix | 4      | 3,845.3 ns | 1,021.48 ns |  55.99 ns |  1.99 |    0.05 | 0.3052 |    5120 B |          NA |
|                      |              |        |            |             |           |       |         |        |           |             |
| **Lodestar_Pairwise**    | **oneWordAffix** | **16**     | **3,067.5 ns** | **3,080.29 ns** | **168.84 ns** |  **1.00** |    **0.07** |      **-** |         **-** |          **NA** |
| Lodestar_HeldPattern | oneWordAffix | 16     | 2,799.2 ns |   973.07 ns |  53.34 ns |  0.91 |    0.05 |      - |      40 B |          NA |
| FuzzySharp_PerText   | oneWordAffix | 16     | 5,317.1 ns |   427.22 ns |  23.42 ns |  1.74 |    0.08 | 0.3052 |    5120 B |          NA |
|                      |              |        |            |             |           |       |         |        |           |             |
| **Lodestar_Pairwise**    | **oneWordAffix** | **32**     | **4,157.5 ns** |   **646.63 ns** |  **35.44 ns** |  **1.00** |    **0.01** |      **-** |         **-** |          **NA** |
| Lodestar_HeldPattern | oneWordAffix | 32     | 4,804.8 ns | 1,084.77 ns |  59.46 ns |  1.16 |    0.02 |      - |      40 B |          NA |
| FuzzySharp_PerText   | oneWordAffix | 32     | 7,548.0 ns | 2,019.40 ns | 110.69 ns |  1.82 |    0.03 | 0.3052 |    5120 B |          NA |
|                      |              |        |            |             |           |       |         |        |           |             |
| **Lodestar_Pairwise**    | **sharing24**    | **4**      | **1,235.4 ns** |    **99.09 ns** |   **5.43 ns** |  **1.00** |    **0.01** |      **-** |         **-** |          **NA** |
| Lodestar_HeldPattern | sharing24    | 4      | 1,196.7 ns |    13.56 ns |   0.74 ns |  0.97 |    0.00 | 0.0019 |      40 B |          NA |
| FuzzySharp_PerText   | sharing24    | 4      | 2,820.8 ns |   456.60 ns |  25.03 ns |  2.28 |    0.02 | 0.3052 |    5120 B |          NA |
|                      |              |        |            |             |           |       |         |        |           |             |
| **Lodestar_Pairwise**    | **sharing24**    | **16**     | **2,364.9 ns** |   **628.12 ns** |  **34.43 ns** |  **1.00** |    **0.02** |      **-** |         **-** |          **NA** |
| Lodestar_HeldPattern | sharing24    | 16     | 1,674.6 ns |   183.09 ns |  10.04 ns |  0.71 |    0.01 | 0.0019 |      40 B |          NA |
| FuzzySharp_PerText   | sharing24    | 16     | 4,553.4 ns | 1,229.93 ns |  67.42 ns |  1.93 |    0.03 | 0.3052 |    5120 B |          NA |
|                      |              |        |            |             |           |       |         |        |           |             |
| **Lodestar_Pairwise**    | **sharing24**    | **32**     | **3,574.5 ns** |   **358.43 ns** |  **19.65 ns** |  **1.00** |    **0.01** |      **-** |         **-** |          **NA** |
| Lodestar_HeldPattern | sharing24    | 32     | 2,399.2 ns |   633.77 ns |  34.74 ns |  0.67 |    0.01 |      - |      40 B |          NA |
| FuzzySharp_PerText   | sharing24    | 32     | 6,776.9 ns | 2,037.21 ns | 111.67 ns |  1.90 |    0.03 | 0.3052 |    5120 B |          NA |
|                      |              |        |            |             |           |       |         |        |           |             |
| **Lodestar_Pairwise**    | **suffixOnly**   | **4**      | **1,867.5 ns** |   **289.43 ns** |  **15.86 ns** |  **1.00** |    **0.01** |      **-** |         **-** |          **NA** |
| Lodestar_HeldPattern | suffixOnly   | 4      | 2,069.0 ns |   386.50 ns |  21.19 ns |  1.11 |    0.01 |      - |      40 B |          NA |
| FuzzySharp_PerText   | suffixOnly   | 4      | 3,963.1 ns | 2,084.27 ns | 114.25 ns |  2.12 |    0.06 | 0.3052 |    5120 B |          NA |
|                      |              |        |            |             |           |       |         |        |           |             |
| **Lodestar_Pairwise**    | **suffixOnly**   | **16**     | **2,885.5 ns** |   **459.79 ns** |  **25.20 ns** |  **1.00** |    **0.01** |      **-** |         **-** |          **NA** |
| Lodestar_HeldPattern | suffixOnly   | 16     | 2,623.4 ns |   332.22 ns |  18.21 ns |  0.91 |    0.01 |      - |      40 B |          NA |
| FuzzySharp_PerText   | suffixOnly   | 16     | 5,510.8 ns |   831.81 ns |  45.59 ns |  1.91 |    0.02 | 0.3052 |    5120 B |          NA |
|                      |              |        |            |             |           |       |         |        |           |             |
| **Lodestar_Pairwise**    | **suffixOnly**   | **32**     | **4,387.9 ns** | **1,046.18 ns** |  **57.34 ns** |  **1.00** |    **0.02** |      **-** |         **-** |          **NA** |
| Lodestar_HeldPattern | suffixOnly   | 32     | 4,199.5 ns |   333.17 ns |  18.26 ns |  0.96 |    0.01 |      - |      40 B |          NA |
| FuzzySharp_PerText   | suffixOnly   | 32     | 7,709.5 ns |   245.51 ns |  13.46 ns |  1.76 |    0.02 | 0.3052 |    5120 B |          NA |
|                      |              |        |            |             |           |       |         |        |           |             |
| **Lodestar_Pairwise**    | **unrelated**    | **4**      |   **803.1 ns** |   **112.13 ns** |   **6.15 ns** |  **1.00** |    **0.01** |      **-** |         **-** |          **NA** |
| Lodestar_HeldPattern | unrelated    | 4      |   303.3 ns |    35.02 ns |   1.92 ns |  0.38 |    0.00 | 0.0024 |      40 B |          NA |
| FuzzySharp_PerText   | unrelated    | 4      | 2,520.0 ns |   730.71 ns |  40.05 ns |  3.14 |    0.05 | 0.3052 |    5120 B |          NA |
|                      |              |        |            |             |           |       |         |        |           |             |
| **Lodestar_Pairwise**    | **unrelated**    | **16**     | **1,698.7 ns** |    **44.36 ns** |   **2.43 ns** |  **1.00** |    **0.00** |      **-** |         **-** |          **NA** |
| Lodestar_HeldPattern | unrelated    | 16     |   708.3 ns |   114.63 ns |   6.28 ns |  0.42 |    0.00 | 0.0019 |      40 B |          NA |
| FuzzySharp_PerText   | unrelated    | 16     | 4,180.2 ns | 1,022.13 ns |  56.03 ns |  2.46 |    0.03 | 0.3052 |    5120 B |          NA |
|                      |              |        |            |             |           |       |         |        |           |             |
| **Lodestar_Pairwise**    | **unrelated**    | **32**     | **3,068.0 ns** |   **518.21 ns** |  **28.40 ns** |  **1.00** |    **0.01** |      **-** |         **-** |          **NA** |
| Lodestar_HeldPattern | unrelated    | 32     | 1,362.5 ns |    66.16 ns |   3.63 ns |  0.44 |    0.00 | 0.0019 |      40 B |          NA |
| FuzzySharp_PerText   | unrelated    | 32     | 6,218.5 ns |   476.09 ns |  26.10 ns |  2.03 |    0.02 | 0.3052 |    5120 B |          NA |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.KMeansFitIncumbentBenchmarks-report-github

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

| Method           | Shape       | Mean         | Error        | StdDev      | Ratio | RatioSD | Gen0     | Gen1     | Gen2     | Allocated  | Alloc Ratio |
|----------------- |------------ |-------------:|-------------:|------------:|------:|--------:|---------:|---------:|---------:|-----------:|------------:|
| **Lodestar_Fit**     | **10000x16x16** |   **2,963.8 μs** |    **196.02 μs** |    **10.74 μs** |  **1.00** |    **0.00** | **257.8125** | **246.0938** | **246.0938** | **1495.92 KB** |       **1.000** |
| NumFlat_Fit      | 10000x16x16 |  19,121.9 μs |  1,925.29 μs |   105.53 μs |  6.45 |    0.04 |        - |        - |        - |   10.33 KB |       0.007 |
| MetaNumerics_Fit | 10000x16x16 |  49,947.7 μs | 35,936.32 μs | 1,969.79 μs | 16.85 |    0.58 |        - |        - |        - |   41.84 KB |       0.028 |
|                  |             |              |              |             |       |         |          |          |          |            |             |
| **Lodestar_Fit**     | **10000x2x8**   |     **432.3 μs** |     **48.58 μs** |     **2.66 μs** |  **1.00** |    **0.01** |  **49.8047** |  **49.8047** |  **49.8047** |  **391.94 KB** |       **1.000** |
| NumFlat_Fit      | 10000x2x8   |   2,687.5 μs |    642.84 μs |    35.24 μs |  6.22 |    0.08 |        - |        - |        - |       3 KB |       0.008 |
| MetaNumerics_Fit | 10000x2x8   |   1,493.3 μs |    571.49 μs |    31.33 μs |  3.45 |    0.07 |   1.9531 |        - |        - |   39.57 KB |       0.101 |
|                  |             |              |              |             |       |         |          |          |          |            |             |
| **Lodestar_Fit**     | **50000x8x32**  |  **13,510.4 μs** |  **2,347.82 μs** |   **128.69 μs** |  **1.00** |    **0.01** | **375.0000** | **375.0000** | **375.0000** | **4309.04 KB** |       **1.000** |
| NumFlat_Fit      | 50000x8x32  | 234,170.9 μs | 47,573.94 μs | 2,607.69 μs | 17.33 |    0.22 |        - |        - |        - |   15.28 KB |       0.004 |
| MetaNumerics_Fit | 50000x8x32  | 369,167.1 μs | 62,413.16 μs | 3,421.08 μs | 27.33 |    0.32 |        - |        - |        - |  199.63 KB |       0.046 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.KMeansLloydIncumbentBenchmarks-report-github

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

| Method         | Shape       | Mean       | Error      | StdDev    | Ratio | RatioSD | Gen0     | Gen1     | Gen2     | Allocated  | Alloc Ratio |
|--------------- |------------ |-----------:|-----------:|----------:|------:|--------:|---------:|---------:|---------:|-----------:|------------:|
| **Lodestar_Lloyd** | **10000x16x16** |   **2.756 ms** |  **0.2673 ms** | **0.0147 ms** |  **1.00** |    **0.01** | **253.9063** | **246.0938** | **246.0938** | **1426.34 KB** |       **1.000** |
| NumFlat_Lloyd  | 10000x16x16 |   8.361 ms |  2.1407 ms | 0.1173 ms |  3.03 |    0.04 |        - |        - |        - |   13.58 KB |       0.010 |
|                |             |            |            |           |       |         |          |          |          |            |             |
| **Lodestar_Lloyd** | **10000x2x8**   |  **13.560 ms** |  **2.1396 ms** | **0.1173 ms** |  **1.00** |    **0.01** |  **46.8750** |  **46.8750** |  **46.8750** |   **360.4 KB** |        **1.00** |
| NumFlat_Lloyd  | 10000x2x8   |  63.999 ms | 42.9566 ms | 2.3546 ms |  4.72 |    0.15 |        - |        - |        - |    96.4 KB |        0.27 |
|                |             |            |            |           |       |         |          |          |          |            |             |
| **Lodestar_Lloyd** | **50000x8x32**  |  **25.255 ms** |  **9.3710 ms** | **0.5137 ms** |  **1.00** |    **0.02** | **343.7500** | **343.7500** | **343.7500** | **3947.55 KB** |       **1.000** |
| NumFlat_Lloyd  | 50000x8x32  | 108.220 ms | 16.2987 ms | 0.8934 ms |  4.29 |    0.08 |        - |        - |        - |   36.34 KB |       0.009 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.LcsGateBenchmarks-report-github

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

| Method     | Band | Mean        | Error         | StdDev     | Ratio | RatioSD | Allocated | Alloc Ratio |
|----------- |----- |------------:|--------------:|-----------:|------:|--------:|----------:|------------:|
| **Dp**         | **8**    |    **64.92 ns** |      **7.483 ns** |   **0.410 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Kernel     | 8    |    31.47 ns |      1.967 ns |   0.108 ns |  0.48 |    0.00 |         - |          NA |
| Dp_Cjk     | 8    |    61.89 ns |      7.283 ns |   0.399 ns |  0.95 |    0.01 |         - |          NA |
| Kernel_Cjk | 8    |    51.05 ns |     11.320 ns |   0.620 ns |  0.79 |    0.01 |         - |          NA |
|            |      |             |               |            |       |         |           |             |
| **Dp**         | **12**   |   **124.25 ns** |    **204.440 ns** |  **11.206 ns** |  **1.01** |    **0.11** |         **-** |          **NA** |
| Kernel     | 12   |    35.07 ns |      3.309 ns |   0.181 ns |  0.28 |    0.02 |         - |          NA |
| Dp_Cjk     | 12   |   124.59 ns |     22.464 ns |   1.231 ns |  1.01 |    0.08 |         - |          NA |
| Kernel_Cjk | 12   |    60.09 ns |     12.630 ns |   0.692 ns |  0.49 |    0.04 |         - |          NA |
|            |      |             |               |            |       |         |           |             |
| **Dp**         | **14**   |   **156.91 ns** |    **214.916 ns** |  **11.780 ns** |  **1.00** |    **0.09** |         **-** |          **NA** |
| Kernel     | 14   |    38.45 ns |     14.036 ns |   0.769 ns |  0.25 |    0.02 |         - |          NA |
| Dp_Cjk     | 14   |   193.50 ns |    333.972 ns |  18.306 ns |  1.24 |    0.13 |         - |          NA |
| Kernel_Cjk | 14   |    63.64 ns |     13.344 ns |   0.731 ns |  0.41 |    0.03 |         - |          NA |
|            |      |             |               |            |       |         |           |             |
| **Dp**         | **16**   |   **395.68 ns** |    **256.972 ns** |  **14.086 ns** |  **1.00** |    **0.04** |         **-** |          **NA** |
| Kernel     | 16   |    40.08 ns |     14.014 ns |   0.768 ns |  0.10 |    0.00 |         - |          NA |
| Dp_Cjk     | 16   |   421.39 ns |    269.125 ns |  14.752 ns |  1.07 |    0.05 |         - |          NA |
| Kernel_Cjk | 16   |    62.55 ns |      6.405 ns |   0.351 ns |  0.16 |    0.00 |         - |          NA |
|            |      |             |               |            |       |         |           |             |
| **Dp**         | **18**   |   **412.90 ns** |     **86.102 ns** |   **4.720 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Kernel     | 18   |    43.34 ns |      3.562 ns |   0.195 ns |  0.10 |    0.00 |         - |          NA |
| Dp_Cjk     | 18   |   411.46 ns |     51.341 ns |   2.814 ns |  1.00 |    0.01 |         - |          NA |
| Kernel_Cjk | 18   |    70.02 ns |     28.187 ns |   1.545 ns |  0.17 |    0.00 |         - |          NA |
|            |      |             |               |            |       |         |           |             |
| **Dp**         | **20**   |   **479.94 ns** |     **76.906 ns** |   **4.215 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Kernel     | 20   |    44.70 ns |      2.381 ns |   0.130 ns |  0.09 |    0.00 |         - |          NA |
| Dp_Cjk     | 20   |   483.17 ns |     55.324 ns |   3.033 ns |  1.01 |    0.01 |         - |          NA |
| Kernel_Cjk | 20   |    68.58 ns |      5.401 ns |   0.296 ns |  0.14 |    0.00 |         - |          NA |
|            |      |             |               |            |       |         |           |             |
| **Dp**         | **24**   |   **619.70 ns** |    **133.515 ns** |   **7.318 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Kernel     | 24   |    50.67 ns |      4.829 ns |   0.265 ns |  0.08 |    0.00 |         - |          NA |
| Dp_Cjk     | 24   |   617.31 ns |    182.457 ns |  10.001 ns |  1.00 |    0.02 |         - |          NA |
| Kernel_Cjk | 24   |    78.37 ns |     40.248 ns |   2.206 ns |  0.13 |    0.00 |         - |          NA |
|            |      |             |               |            |       |         |           |             |
| **Dp**         | **32**   |   **935.86 ns** |    **160.080 ns** |   **8.775 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Kernel     | 32   |    60.97 ns |      9.075 ns |   0.497 ns |  0.07 |    0.00 |         - |          NA |
| Dp_Cjk     | 32   |   904.21 ns |     79.149 ns |   4.338 ns |  0.97 |    0.01 |         - |          NA |
| Kernel_Cjk | 32   |    90.33 ns |     16.076 ns |   0.881 ns |  0.10 |    0.00 |         - |          NA |
|            |      |             |               |            |       |         |           |             |
| **Dp**         | **48**   | **1,733.95 ns** |    **129.807 ns** |   **7.115 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Kernel     | 48   |    73.60 ns |      8.254 ns |   0.452 ns |  0.04 |    0.00 |         - |          NA |
| Dp_Cjk     | 48   | 1,769.13 ns |    355.137 ns |  19.466 ns |  1.02 |    0.01 |         - |          NA |
| Kernel_Cjk | 48   |   130.15 ns |     33.898 ns |   1.858 ns |  0.08 |    0.00 |         - |          NA |
|            |      |             |               |            |       |         |           |             |
| **Dp**         | **64**   | **3,825.58 ns** | **13,055.079 ns** | **715.593 ns** |  **1.03** |    **0.25** |         **-** |          **NA** |
| Kernel     | 64   |    97.59 ns |      3.801 ns |   0.208 ns |  0.03 |    0.00 |         - |          NA |
| Dp_Cjk     | 64   | 3,085.75 ns |    324.369 ns |  17.780 ns |  0.83 |    0.15 |         - |          NA |
| Kernel_Cjk | 64   |   160.28 ns |     21.514 ns |   1.179 ns |  0.04 |    0.01 |         - |          NA |
|            |      |             |               |            |       |         |           |             |
| **Dp**         | **96**   | **5,529.82 ns** |    **382.610 ns** |  **20.972 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| Kernel     | 96   |   204.38 ns |     15.335 ns |   0.841 ns |  0.04 |    0.00 |         - |          NA |
| Dp_Cjk     | 96   | 5,638.78 ns |  1,102.540 ns |  60.434 ns |  1.02 |    0.01 |         - |          NA |
| Kernel_Cjk | 96   |   526.97 ns |    205.291 ns |  11.253 ns |  0.10 |    0.00 |         - |          NA |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.LevenshteinBenchmarks-report-github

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

| Method                     | Length | Mean         | Error        | StdDev     | Ratio | RatioSD | Allocated | Alloc Ratio |
|--------------------------- |------- |-------------:|-------------:|-----------:|------:|--------:|----------:|------------:|
| **Distance_Utf16**             | **8**      |     **13.18 ns** |     **1.841 ns** |   **0.101 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Distance_Utf16_Cjk         | 8      |     13.32 ns |     1.241 ns |   0.068 ns |  1.01 |    0.01 |         - |          NA |
| Distance_CodePoint         | 8      |     89.66 ns |    20.757 ns |   1.138 ns |  6.80 |    0.09 |         - |          NA |
| NormalizedSimilarity_Utf16 | 8      |     13.70 ns |     4.389 ns |   0.241 ns |  1.04 |    0.02 |         - |          NA |
|                            |        |              |              |            |       |         |           |             |
| **Distance_Utf16**             | **64**     |    **193.68 ns** |    **21.618 ns** |   **1.185 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Distance_Utf16_Cjk         | 64     |    222.78 ns |     6.474 ns |   0.355 ns |  1.15 |    0.01 |         - |          NA |
| Distance_CodePoint         | 64     |    424.05 ns |    50.110 ns |   2.747 ns |  2.19 |    0.02 |         - |          NA |
| NormalizedSimilarity_Utf16 | 64     |    197.46 ns |    65.178 ns |   3.573 ns |  1.02 |    0.02 |         - |          NA |
|                            |        |              |              |            |       |         |           |             |
| **Distance_Utf16**             | **128**    |    **530.30 ns** |    **81.688 ns** |   **4.478 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Distance_Utf16_Cjk         | 128    |  1,071.49 ns |   117.653 ns |   6.449 ns |  2.02 |    0.02 |         - |          NA |
| Distance_CodePoint         | 128    |    932.83 ns |    53.798 ns |   2.949 ns |  1.76 |    0.01 |         - |          NA |
| NormalizedSimilarity_Utf16 | 128    |    532.60 ns |    87.301 ns |   4.785 ns |  1.00 |    0.01 |         - |          NA |
|                            |        |              |              |            |       |         |           |             |
| **Distance_Utf16**             | **512**    |  **6,981.53 ns** | **2,272.121 ns** | **124.543 ns** |  **1.00** |    **0.02** |         **-** |          **NA** |
| Distance_Utf16_Cjk         | 512    | 10,047.02 ns | 1,263.468 ns |  69.255 ns |  1.44 |    0.02 |         - |          NA |
| Distance_CodePoint         | 512    |  8,242.35 ns | 1,655.767 ns |  90.758 ns |  1.18 |    0.02 |         - |          NA |
| NormalizedSimilarity_Utf16 | 512    |  7,024.79 ns | 1,261.157 ns |  69.128 ns |  1.01 |    0.02 |         - |          NA |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.LevenshteinCodePointBenchmarks-report-github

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

| Method             | Length | Distinct | Mean         | Error        | StdDev      | Ratio | RatioSD | Allocated | Alloc Ratio |
|------------------- |------- |--------- |-------------:|-------------:|------------:|------:|--------:|----------:|------------:|
| **Distance_CodePoint** | **16**     | **32**       |     **203.2 ns** |     **39.36 ns** |     **2.16 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Distance_Utf16     | 16     | 32       |     140.9 ns |     15.71 ns |     0.86 ns |  0.69 |    0.01 |         - |          NA |
|                    |        |          |              |              |             |       |         |           |             |
| **Distance_CodePoint** | **16**     | **512**      |     **205.8 ns** |     **54.53 ns** |     **2.99 ns** |  **1.00** |    **0.02** |         **-** |          **NA** |
| Distance_Utf16     | 16     | 512      |     138.3 ns |     10.69 ns |     0.59 ns |  0.67 |    0.01 |         - |          NA |
|                    |        |          |              |              |             |       |         |           |             |
| **Distance_CodePoint** | **24**     | **32**       |     **253.2 ns** |     **15.20 ns** |     **0.83 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| Distance_Utf16     | 24     | 32       |     198.1 ns |     99.85 ns |     5.47 ns |  0.78 |    0.02 |         - |          NA |
|                    |        |          |              |              |             |       |         |           |             |
| **Distance_CodePoint** | **24**     | **512**      |     **258.1 ns** |     **57.75 ns** |     **3.17 ns** |  **1.00** |    **0.02** |         **-** |          **NA** |
| Distance_Utf16     | 24     | 512      |     200.0 ns |     22.60 ns |     1.24 ns |  0.78 |    0.01 |         - |          NA |
|                    |        |          |              |              |             |       |         |           |             |
| **Distance_CodePoint** | **32**     | **32**       |     **309.5 ns** |     **48.09 ns** |     **2.64 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Distance_Utf16     | 32     | 32       |     260.9 ns |     57.18 ns |     3.13 ns |  0.84 |    0.01 |         - |          NA |
|                    |        |          |              |              |             |       |         |           |             |
| **Distance_CodePoint** | **32**     | **512**      |     **303.4 ns** |     **33.14 ns** |     **1.82 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Distance_Utf16     | 32     | 512      |     253.9 ns |     57.60 ns |     3.16 ns |  0.84 |    0.01 |         - |          NA |
|                    |        |          |              |              |             |       |         |           |             |
| **Distance_CodePoint** | **40**     | **32**       |     **364.6 ns** |     **21.76 ns** |     **1.19 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| Distance_Utf16     | 40     | 32       |     696.1 ns |     94.45 ns |     5.18 ns |  1.91 |    0.01 |         - |          NA |
|                    |        |          |              |              |             |       |         |           |             |
| **Distance_CodePoint** | **40**     | **512**      |     **376.9 ns** |    **129.55 ns** |     **7.10 ns** |  **1.00** |    **0.02** |         **-** |          **NA** |
| Distance_Utf16     | 40     | 512      |     687.7 ns |     27.68 ns |     1.52 ns |  1.83 |    0.03 |         - |          NA |
|                    |        |          |              |              |             |       |         |           |             |
| **Distance_CodePoint** | **128**    | **32**       |   **1,199.6 ns** |    **133.11 ns** |     **7.30 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Distance_Utf16     | 128    | 32       |   3,315.1 ns |    325.52 ns |    17.84 ns |  2.76 |    0.02 |         - |          NA |
|                    |        |          |              |              |             |       |         |           |             |
| **Distance_CodePoint** | **128**    | **512**      |   **1,105.6 ns** |    **102.30 ns** |     **5.61 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Distance_Utf16     | 128    | 512      |   3,275.7 ns |    694.45 ns |    38.07 ns |  2.96 |    0.03 |         - |          NA |
|                    |        |          |              |              |             |       |         |           |             |
| **Distance_CodePoint** | **512**    | **32**       |   **9,308.7 ns** |    **759.02 ns** |    **41.60 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Distance_Utf16     | 512    | 32       |  35,990.9 ns |  2,816.43 ns |   154.38 ns |  3.87 |    0.02 |         - |          NA |
|                    |        |          |              |              |             |       |         |           |             |
| **Distance_CodePoint** | **512**    | **512**      | **309,217.9 ns** | **81,113.01 ns** | **4,446.08 ns** |  **1.00** |    **0.02** |         **-** |          **NA** |
| Distance_Utf16     | 512    | 512      |  35,604.1 ns |  3,056.92 ns |   167.56 ns |  0.12 |    0.00 |         - |          NA |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.LevenshteinIncumbentBenchmarks-report-github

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

| Method               | Length | Mean          | Error          | StdDev        | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|--------------------- |------- |--------------:|---------------:|--------------:|------:|--------:|-------:|----------:|------------:|
| **Lodestar**             | **8**      |      **13.66 ns** |       **7.722 ns** |      **0.423 ns** |  **1.00** |    **0.04** |      **-** |         **-** |          **NA** |
| Fastenshtein         | 8      |      49.49 ns |      15.686 ns |      0.860 ns |  3.63 |    0.11 | 0.0033 |      56 B |          NA |
| Quickenshtein        | 8      |      45.90 ns |      22.999 ns |      1.261 ns |  3.36 |    0.12 |      - |         - |          NA |
| F23_StringSimilarity | 8      |      89.17 ns |      39.342 ns |      2.156 ns |  6.53 |    0.22 | 0.0076 |     128 B |          NA |
|                      |        |               |                |               |       |         |        |           |             |
| **Lodestar**             | **64**     |     **195.63 ns** |      **10.692 ns** |      **0.586 ns** |  **1.00** |    **0.00** |      **-** |         **-** |          **NA** |
| Fastenshtein         | 64     |   2,848.14 ns |     523.175 ns |     28.677 ns | 14.56 |    0.13 | 0.0153 |     280 B |          NA |
| Quickenshtein        | 64     |     727.93 ns |     141.260 ns |      7.743 ns |  3.72 |    0.04 |      - |         - |          NA |
| F23_StringSimilarity | 64     |   4,972.17 ns |     890.903 ns |     48.833 ns | 25.42 |    0.23 | 0.0305 |     576 B |          NA |
|                      |        |               |                |               |       |         |        |           |             |
| **Lodestar**             | **512**    |   **7,078.60 ns** |   **2,736.843 ns** |    **150.016 ns** |  **1.00** |    **0.03** |      **-** |         **-** |          **NA** |
| Fastenshtein         | 512    | 230,177.50 ns |  92,102.916 ns |  5,048.472 ns | 32.53 |    0.86 |      - |    2072 B |          NA |
| Quickenshtein        | 512    |  18,872.66 ns |     764.950 ns |     41.929 ns |  2.67 |    0.05 |      - |         - |          NA |
| F23_StringSimilarity | 512    | 391,721.32 ns | 245,108.347 ns | 13,435.216 ns | 55.36 |    1.93 |      - |    4160 B |          NA |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.ManyLabelsMetricsBenchmarks-report-github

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

| Method            | Labels | Mean     | Error    | StdDev  | Gen0    | Gen1    | Allocated |
|------------------ |------- |---------:|---------:|--------:|--------:|--------:|----------:|
| **F1Macro**           | **1000**   | **254.2 μs** | **25.34 μs** | **1.39 μs** |  **3.9063** |       **-** |  **67.71 KB** |
| PrecisionWeighted | 1000   | 257.6 μs | 62.09 μs | 3.40 μs |  3.9063 |       - |  67.71 KB |
| ReportRows        | 1000   | 282.5 μs | 54.16 μs | 2.97 μs |  9.2773 |  2.9297 | 153.98 KB |
| **F1Macro**           | **5000**   | **325.0 μs** | **21.89 μs** | **1.20 μs** | **20.5078** |  **6.3477** | **337.24 KB** |
| PrecisionWeighted | 5000   | 330.7 μs | 53.25 μs | 2.92 μs | 20.5078 |  6.3477 | 337.24 KB |
| ReportRows        | 5000   | 466.5 μs | 51.87 μs | 2.84 μs | 46.8750 | 17.0898 | 767.27 KB |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.MetaNumericsPcaBenchmarks-report-github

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

| Method                          | Shape   | Mean          | Error         | StdDev       | Ratio  | RatioSD | Gen0     | Gen1     | Gen2     | Allocated   | Alloc Ratio |
|-------------------------------- |-------- |--------------:|--------------:|-------------:|-------:|--------:|---------:|---------:|---------:|------------:|------------:|
| **Lodestar_ExplainedVarianceRatio** | **2000x10** |      **75.76 μs** |      **8.930 μs** |     **0.490 μs** |   **1.00** |    **0.01** |   **0.1221** |        **-** |        **-** |     **2.45 KB** |        **1.00** |
| MetaNumerics_VarianceFraction   | 2000x10 |  62,524.92 μs |  9,054.021 μs |   496.281 μs | 825.36 |    7.32 | 888.8889 | 888.8889 | 888.8889 | 31415.21 KB |   12,806.20 |
|                                 |         |               |               |              |        |         |          |          |          |             |             |
| **Lodestar_ExplainedVarianceRatio** | **2000x50** |   **1,650.78 μs** |    **374.120 μs** |    **20.507 μs** |   **1.00** |    **0.02** |   **1.9531** |        **-** |        **-** |    **42.14 KB** |        **1.00** |
| MetaNumerics_VarianceFraction   | 2000x50 | 301,984.72 μs | 98,408.831 μs | 5,394.120 μs | 182.95 |    3.44 | 500.0000 | 500.0000 | 500.0000 | 32058.41 KB |      760.73 |
|                                 |         |               |               |              |        |         |          |          |          |             |             |
| **Lodestar_ExplainedVarianceRatio** | **200x10**  |      **13.22 μs** |      **0.423 μs** |     **0.023 μs** |   **1.00** |    **0.00** |   **0.1373** |        **-** |        **-** |     **2.45 KB** |        **1.00** |
| MetaNumerics_VarianceFraction   | 200x10  |     578.89 μs |  1,251.006 μs |    68.572 μs |  43.79 |    4.49 |  99.6094 |  99.6094 |  99.6094 |   329.71 KB |      134.40 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.MetricsBenchmarks-report-github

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

| Method         | Samples | Classes | Mean           | Error           | StdDev       | Gen0   | Allocated |
|--------------- |-------- |-------- |---------------:|----------------:|-------------:|-------:|----------:|
| **Matrix**         | **1000**    | **2**       |     **2,447.6 ns** |       **546.62 ns** |     **29.96 ns** | **0.0229** |     **400 B** |
| MatrixWeighted | 1000    | 2       |     4,060.4 ns |       417.50 ns |     22.88 ns | 0.0229 |     400 B |
| AccuracyScore  | 1000    | 2       |       116.1 ns |        22.27 ns |      1.22 ns |      - |         - |
| F1Macro        | 1000    | 2       |     2,394.2 ns |       354.91 ns |     19.45 ns | 0.0381 |     656 B |
| Report         | 1000    | 2       |     3,721.3 ns |       844.24 ns |     46.28 ns | 0.3166 |    5336 B |
| **Matrix**         | **1000**    | **10**      |     **2,291.5 ns** |     **1,201.96 ns** |     **65.88 ns** | **0.0763** |    **1336 B** |
| MatrixWeighted | 1000    | 10      |     4,420.8 ns |     2,844.87 ns |    155.94 ns | 0.0763 |    1336 B |
| AccuracyScore  | 1000    | 10      |       115.0 ns |        27.51 ns |      1.51 ns |      - |         - |
| F1Macro        | 1000    | 10      |     2,233.4 ns |     1,433.53 ns |     78.58 ns | 0.1106 |    1880 B |
| Report         | 1000    | 10      |     5,587.8 ns |     3,140.49 ns |    172.14 ns | 0.7324 |   12360 B |
| **Matrix**         | **100000**  | **2**       |   **219,829.6 ns** |    **17,557.35 ns** |    **962.38 ns** |      **-** |     **400 B** |
| MatrixWeighted | 100000  | 2       |   390,094.3 ns |   151,736.82 ns |  8,317.21 ns |      - |     400 B |
| AccuracyScore  | 100000  | 2       |     5,978.1 ns |       226.70 ns |     12.43 ns |      - |         - |
| F1Macro        | 100000  | 2       |   224,309.7 ns |    40,842.83 ns |  2,238.73 ns |      - |     656 B |
| Report         | 100000  | 2       |   222,151.8 ns |    23,378.30 ns |  1,281.44 ns | 0.2441 |    5360 B |
| **Matrix**         | **100000**  | **10**      |   **186,073.5 ns** |    **26,450.56 ns** |  **1,449.84 ns** |      **-** |    **1336 B** |
| MatrixWeighted | 100000  | 10      |   507,745.6 ns |   160,974.46 ns |  8,823.55 ns |      - |    1337 B |
| AccuracyScore  | 100000  | 10      |     5,926.2 ns |       646.24 ns |     35.42 ns |      - |         - |
| F1Macro        | 100000  | 10      |   173,111.3 ns |    20,182.80 ns |  1,106.29 ns |      - |    1880 B |
| Report         | 100000  | 10      |   191,617.4 ns |    13,055.24 ns |    715.60 ns | 0.7324 |   12704 B |
| **Matrix**         | **1000000** | **2**       | **2,229,675.7 ns** |   **570,828.14 ns** | **31,289.02 ns** |      **-** |     **403 B** |
| MatrixWeighted | 1000000 | 2       | 4,605,433.4 ns |   723,750.74 ns | 39,671.22 ns |      - |     404 B |
| AccuracyScore  | 1000000 | 2       |    78,607.0 ns |    12,014.20 ns |    658.54 ns |      - |         - |
| F1Macro        | 1000000 | 2       | 2,233,979.0 ns |   380,713.75 ns | 20,868.21 ns |      - |     659 B |
| Report         | 1000000 | 2       | 2,249,088.8 ns |   454,050.12 ns | 24,888.02 ns |      - |    5379 B |
| **Matrix**         | **1000000** | **10**      | **2,022,646.7 ns** |   **549,282.76 ns** | **30,108.04 ns** |      **-** |    **1339 B** |
| MatrixWeighted | 1000000 | 10      | 5,435,292.5 ns | 1,346,370.76 ns | 73,799.12 ns |      - |    1342 B |
| AccuracyScore  | 1000000 | 10      |    78,715.1 ns |    12,380.57 ns |    678.62 ns |      - |         - |
| F1Macro        | 1000000 | 10      | 1,741,254.8 ns |    48,097.04 ns |  2,636.36 ns |      - |    1881 B |
| Report         | 1000000 | 10      | 1,853,346.1 ns | 1,600,134.35 ns | 87,708.76 ns |      - |   12747 B |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.MetricsIncumbentBenchmarks-report-github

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

| Method   | Samples | Request       | Mean           | Error         | StdDev        | Ratio    | RatioSD | Gen0     | Gen1     | Gen2     | Allocated  | Alloc Ratio |
|--------- |-------- |-------------- |---------------:|--------------:|--------------:|---------:|--------:|---------:|---------:|---------:|-----------:|------------:|
| **Lodestar** | **100000**  | **Bundle**        |   **4,809.667 μs** |  **1,969.151 μs** |   **107.9358 μs** |     **1.00** |    **0.03** |        **-** |        **-** |        **-** |     **1280 B** |        **1.00** |
| MlNet    | 100000  | Bundle        |  23,680.093 μs |  6,928.349 μs |   379.7662 μs |     4.93 |    0.12 | 593.7500 | 593.7500 | 593.7500 |  5090163 B |    3,976.69 |
|          |         |               |                |               |               |          |         |          |          |          |            |             |
| **Lodestar** | **100000**  | **AccuracyAlone** |       **6.003 μs** |      **1.478 μs** |     **0.0810 μs** |     **1.00** |    **0.02** |        **-** |        **-** |        **-** |          **-** |          **NA** |
| MlNet    | 100000  | AccuracyAlone |  23,354.172 μs |  4,065.198 μs |   222.8272 μs | 3,891.15 |   55.58 | 593.7500 | 593.7500 | 593.7500 |  5089754 B |          NA |
|          |         |               |                |               |               |          |         |          |          |          |            |             |
| **Lodestar** | **1000000** | **Bundle**        |  **87,156.409 μs** | **44,747.555 μs** | **2,452.7645 μs** |     **1.00** |    **0.03** |        **-** |        **-** |        **-** |     **1563 B** |        **1.00** |
| MlNet    | 1000000 | Bundle        | 167,034.377 μs | 20,884.985 μs | 1,144.7765 μs |     1.92 |    0.05 |        - |        - |        - | 23228948 B |   14,861.77 |
|          |         |               |                |               |               |          |         |          |          |          |            |             |
| **Lodestar** | **1000000** | **AccuracyAlone** |      **78.227 μs** |     **10.180 μs** |     **0.5580 μs** |     **1.00** |    **0.01** |        **-** |        **-** |        **-** |          **-** |          **NA** |
| MlNet    | 1000000 | AccuracyAlone | 141,010.714 μs | 26,524.163 μs | 1,453.8789 μs | 1,802.65 |   19.60 | 250.0000 | 250.0000 | 250.0000 | 23229754 B |          NA |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.MultiClassRocAucBenchmarks-report-github

_As of 2026-11-17, measured at commit `e501d10d5f1f806836c305d556184ea4d8a7e60a`._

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

| Method    | Samples | Mean        | Error     | StdDev    | Allocated |
|---------- |-------- |------------:|----------:|----------:|----------:|
| **OneVsRest** | **100000**  |    **49.85 ms** |  **12.96 ms** |  **0.710 ms** |         **-** |
| OneVsOne  | 100000  |    87.97 ms |  29.29 ms |  1.605 ms |  803531 B |
| **OneVsRest** | **1000000** |   **846.74 ms** | **136.03 ms** |  **7.456 ms** |         **-** |
| OneVsOne  | 1000000 | 1,255.41 ms | 536.27 ms | 29.395 ms | 8005264 B |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.MultilabelConfusionMatrixBenchmarks-report-github

_As of 2026-11-17, measured at commit `e501d10d5f1f806836c305d556184ea4d8a7e60a`._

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

| Method           | Rows   | Mean      | Error      | StdDev    | Gen0      | Gen1      | Gen2     | Allocated   |
|----------------- |------- |----------:|-----------:|----------:|----------:|----------:|---------:|------------:|
| PerLabel         | 100000 |  7.044 ms |  0.3609 ms | 0.0198 ms |         - |         - |        - |     7.84 KB |
| PerLabelWeighted | 100000 | 10.638 ms |  0.8929 ms | 0.0489 ms |         - |         - |        - |     7.85 KB |
| PerSample        | 100000 | 75.120 ms | 19.9700 ms | 1.0946 ms | 2000.0000 | 1857.1429 | 571.4286 | 39063.01 KB |
| PerClass         | 100000 |  4.136 ms |  0.5827 ms | 0.0319 ms |         - |         - |        - |     7.99 KB |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.MyersGateBenchmarks-report-github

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

| Method     | Band | Mean        | Error        | StdDev    | Ratio | RatioSD | Allocated | Alloc Ratio |
|----------- |----- |------------:|-------------:|----------:|------:|--------:|----------:|------------:|
| **Dp**         | **4**    |    **43.86 ns** |     **6.588 ns** |  **0.361 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Kernel     | 4    |    41.41 ns |    11.130 ns |  0.610 ns |  0.94 |    0.01 |         - |          NA |
| Dp_Cjk     | 4    |    43.31 ns |     9.116 ns |  0.500 ns |  0.99 |    0.01 |         - |          NA |
| Kernel_Cjk | 4    |    43.13 ns |    10.570 ns |  0.579 ns |  0.98 |    0.01 |         - |          NA |
|            |      |             |              |           |       |         |           |             |
| **Dp**         | **6**    |    **57.63 ns** |     **5.745 ns** |  **0.315 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Kernel     | 6    |    43.26 ns |    10.807 ns |  0.592 ns |  0.75 |    0.01 |         - |          NA |
| Dp_Cjk     | 6    |    57.72 ns |     8.530 ns |  0.468 ns |  1.00 |    0.01 |         - |          NA |
| Kernel_Cjk | 6    |    69.81 ns |     2.489 ns |  0.136 ns |  1.21 |    0.01 |         - |          NA |
|            |      |             |              |           |       |         |           |             |
| **Dp**         | **8**    |    **77.86 ns** |    **20.844 ns** |  **1.143 ns** |  **1.00** |    **0.02** |         **-** |          **NA** |
| Kernel     | 8    |    52.08 ns |    19.205 ns |  1.053 ns |  0.67 |    0.01 |         - |          NA |
| Dp_Cjk     | 8    |    78.28 ns |    20.060 ns |  1.100 ns |  1.01 |    0.02 |         - |          NA |
| Kernel_Cjk | 8    |    89.70 ns |     9.429 ns |  0.517 ns |  1.15 |    0.02 |         - |          NA |
|            |      |             |              |           |       |         |           |             |
| **Dp**         | **10**   |   **105.00 ns** |     **7.309 ns** |  **0.401 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| Kernel     | 10   |    55.09 ns |     2.293 ns |  0.126 ns |  0.52 |    0.00 |         - |          NA |
| Dp_Cjk     | 10   |   120.82 ns |    22.639 ns |  1.241 ns |  1.15 |    0.01 |         - |          NA |
| Kernel_Cjk | 10   |    78.50 ns |     2.113 ns |  0.116 ns |  0.75 |    0.00 |         - |          NA |
|            |      |             |              |           |       |         |           |             |
| **Dp**         | **12**   |   **144.50 ns** |    **69.361 ns** |  **3.802 ns** |  **1.00** |    **0.03** |         **-** |          **NA** |
| Kernel     | 12   |    62.28 ns |     9.452 ns |  0.518 ns |  0.43 |    0.01 |         - |          NA |
| Dp_Cjk     | 12   |   139.81 ns |    34.924 ns |  1.914 ns |  0.97 |    0.03 |         - |          NA |
| Kernel_Cjk | 12   |    86.18 ns |     6.302 ns |  0.345 ns |  0.60 |    0.01 |         - |          NA |
|            |      |             |              |           |       |         |           |             |
| **Dp**         | **16**   |   **218.32 ns** |    **20.003 ns** |  **1.096 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Kernel     | 16   |    72.63 ns |     8.874 ns |  0.486 ns |  0.33 |    0.00 |         - |          NA |
| Dp_Cjk     | 16   |   267.30 ns |    33.357 ns |  1.828 ns |  1.22 |    0.01 |         - |          NA |
| Kernel_Cjk | 16   |    96.42 ns |     9.720 ns |  0.533 ns |  0.44 |    0.00 |         - |          NA |
|            |      |             |              |           |       |         |           |             |
| **Dp**         | **24**   |   **451.62 ns** |    **47.559 ns** |  **2.607 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Kernel     | 24   |    96.92 ns |    12.135 ns |  0.665 ns |  0.21 |    0.00 |         - |          NA |
| Dp_Cjk     | 24   |   452.99 ns |    62.723 ns |  3.438 ns |  1.00 |    0.01 |         - |          NA |
| Kernel_Cjk | 24   |   128.80 ns |    11.757 ns |  0.644 ns |  0.29 |    0.00 |         - |          NA |
|            |      |             |              |           |       |         |           |             |
| **Dp**         | **32**   |   **796.00 ns** |    **87.484 ns** |  **4.795 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Kernel     | 32   |   123.13 ns |    62.913 ns |  3.448 ns |  0.15 |    0.00 |         - |          NA |
| Dp_Cjk     | 32   |   804.72 ns |   138.477 ns |  7.590 ns |  1.01 |    0.01 |         - |          NA |
| Kernel_Cjk | 32   |   152.65 ns |     6.036 ns |  0.331 ns |  0.19 |    0.00 |         - |          NA |
|            |      |             |              |           |       |         |           |             |
| **Dp**         | **48**   | **1,809.87 ns** |   **257.759 ns** | **14.129 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Kernel     | 48   |   179.43 ns |    21.096 ns |  1.156 ns |  0.10 |    0.00 |         - |          NA |
| Dp_Cjk     | 48   | 1,809.01 ns |    99.602 ns |  5.460 ns |  1.00 |    0.01 |         - |          NA |
| Kernel_Cjk | 48   |   206.74 ns |    18.208 ns |  0.998 ns |  0.11 |    0.00 |         - |          NA |
|            |      |             |              |           |       |         |           |             |
| **Dp**         | **64**   | **3,090.43 ns** |   **294.915 ns** | **16.165 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Kernel     | 64   |   221.15 ns |    15.973 ns |  0.876 ns |  0.07 |    0.00 |         - |          NA |
| Dp_Cjk     | 64   | 3,148.54 ns |   305.296 ns | 16.734 ns |  1.02 |    0.01 |         - |          NA |
| Kernel_Cjk | 64   |   262.00 ns |     1.510 ns |  0.083 ns |  0.08 |    0.00 |         - |          NA |
|            |      |             |              |           |       |         |           |             |
| **Dp**         | **96**   | **9,108.89 ns** | **1,474.954 ns** | **80.847 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Kernel     | 96   |   454.12 ns |   179.815 ns |  9.856 ns |  0.05 |    0.00 |         - |          NA |
| Dp_Cjk     | 96   | 6,999.69 ns |   387.873 ns | 21.261 ns |  0.77 |    0.01 |         - |          NA |
| Kernel_Cjk | 96   |   841.99 ns |    27.855 ns |  1.527 ns |  0.09 |    0.00 |         - |          NA |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.OsaBenchmarks-report-github

_As of 2026-11-19, measured at commit `9336c7aaf27dfc658cb7d852f6b6e5d7d7b89264`._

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

| Method             | Length | Mean         | Error         | StdDev     | Ratio | RatioSD | Allocated | Alloc Ratio |
|------------------- |------- |-------------:|--------------:|-----------:|------:|--------:|----------:|------------:|
| **Distance_Utf16**     | **8**      |     **38.54 ns** |      **0.488 ns** |   **0.027 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| Distance_CodePoint | 8      |    129.45 ns |      7.306 ns |   0.400 ns |  3.36 |    0.01 |         - |          NA |
|                    |        |              |               |            |       |         |           |             |
| **Distance_Utf16**     | **32**     |    **158.14 ns** |    **115.448 ns** |   **6.328 ns** |  **1.00** |    **0.05** |         **-** |          **NA** |
| Distance_CodePoint | 32     |  1,385.39 ns |    476.885 ns |  26.140 ns |  8.77 |    0.33 |         - |          NA |
|                    |        |              |               |            |       |         |           |             |
| **Distance_Utf16**     | **64**     |    **324.30 ns** |     **20.775 ns** |   **1.139 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| Distance_CodePoint | 64     |  8,708.20 ns |  2,109.838 ns | 115.647 ns | 26.85 |    0.32 |         - |          NA |
|                    |        |              |               |            |       |         |           |             |
| **Distance_Utf16**     | **128**    | **50,206.33 ns** | **17,000.234 ns** | **931.840 ns** |  **1.00** |    **0.02** |         **-** |          **NA** |
| Distance_CodePoint | 128    | 49,647.82 ns |  4,185.563 ns | 229.425 ns |  0.99 |    0.02 |         - |          NA |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.PartialFitBenchmarks-report-github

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

| Method                | RowCount | BatchCount | Mean        | Error      | StdDev    | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|---------------------- |--------- |----------- |------------:|-----------:|----------:|------:|--------:|-------:|----------:|------------:|
| **WholeFit**              | **10000**    | **10**         |   **135.25 μs** |  **45.439 μs** |  **2.491 μs** |  **1.00** |    **0.02** |      **-** |     **800 B** |        **1.00** |
| BatchedFit            | 10000    | 10         |   140.46 μs |  14.926 μs |  0.818 μs |  1.04 |    0.02 | 0.2441 |    7784 B |        9.73 |
| SparseFit             | 10000    | 10         |    30.99 μs |   2.485 μs |  0.136 μs |  0.23 |    0.00 |      - |     800 B |        1.00 |
| DenseFitOfTheSameData | 10000    | 10         |   150.19 μs |  54.811 μs |  3.004 μs |  1.11 |    0.03 |      - |     800 B |        1.00 |
|                       |          |            |             |            |           |       |         |        |           |             |
| **WholeFit**              | **10000**    | **100**        |   **134.16 μs** |   **5.296 μs** |  **0.290 μs** |  **1.00** |    **0.00** |      **-** |     **800 B** |        **1.00** |
| BatchedFit            | 10000    | 100        |   161.92 μs |  66.845 μs |  3.664 μs |  1.21 |    0.02 | 4.6387 |   77624 B |       97.03 |
| SparseFit             | 10000    | 100        |    31.42 μs |  14.732 μs |  0.807 μs |  0.23 |    0.01 |      - |     800 B |        1.00 |
| DenseFitOfTheSameData | 10000    | 100        |   142.68 μs |  34.836 μs |  1.909 μs |  1.06 |    0.01 |      - |     800 B |        1.00 |
|                       |          |            |             |            |           |       |         |        |           |             |
| **WholeFit**              | **100000**   | **10**         | **1,340.39 μs** | **169.186 μs** |  **9.274 μs** |  **1.00** |    **0.01** |      **-** |     **801 B** |        **1.00** |
| BatchedFit            | 100000   | 10         | 1,404.90 μs | 412.886 μs | 22.632 μs |  1.05 |    0.02 |      - |    7785 B |        9.72 |
| SparseFit             | 100000   | 10         |   778.87 μs | 123.291 μs |  6.758 μs |  0.58 |    0.01 |      - |     801 B |        1.00 |
| DenseFitOfTheSameData | 100000   | 10         | 1,485.25 μs | 180.612 μs |  9.900 μs |  1.11 |    0.01 |      - |     801 B |        1.00 |
|                       |          |            |             |            |           |       |         |        |           |             |
| **WholeFit**              | **100000**   | **100**        | **1,340.52 μs** | **115.067 μs** |  **6.307 μs** |  **1.00** |    **0.01** |      **-** |     **801 B** |        **1.00** |
| BatchedFit            | 100000   | 100        | 1,387.27 μs |  85.037 μs |  4.661 μs |  1.03 |    0.01 | 3.9063 |   77625 B |       96.91 |
| SparseFit             | 100000   | 100        |   776.84 μs |  27.911 μs |  1.530 μs |  0.58 |    0.00 |      - |     801 B |        1.00 |
| DenseFitOfTheSameData | 100000   | 100        | 1,501.91 μs | 653.591 μs | 35.826 μs |  1.12 |    0.02 |      - |     801 B |        1.00 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.PartialRatioLongNeedleBenchmarks-report-github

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

| Method      | NeedleLength | Mean       | Error       | StdDev     | Allocated |
|------------ |------------- |-----------:|------------:|-----------:|----------:|
| **Embedded**    | **65**           |   **6.111 μs** |   **2.2476 μs** |  **0.1232 μs** |         **-** |
| EqualLength | 65           |   1.597 μs |   0.5398 μs |  0.0296 μs |         - |
| **Embedded**    | **128**          |  **22.655 μs** |   **3.2720 μs** |  **0.1793 μs** |         **-** |
| EqualLength | 128          |   3.080 μs |   2.4799 μs |  0.1359 μs |         - |
| **Embedded**    | **512**          | **963.101 μs** | **326.5340 μs** | **17.8984 μs** |         **-** |
| EqualLength | 512          |  25.045 μs |   3.2507 μs |  0.1782 μs |         - |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.PartitionValidityBenchmarks-report-github

_As of 2026-11-17, measured at commit `e501d10d5f1f806836c305d556184ea4d8a7e60a`._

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

| Method                | Samples | Mean     | Error    | StdDev   | Gen0     | Gen1     | Gen2     | Allocated |
|---------------------- |-------- |---------:|---------:|---------:|---------:|---------:|---------:|----------:|
| DaviesBouldinScore    | 1000000 | 10.23 ms | 3.494 ms | 0.191 ms | 140.6250 | 140.6250 | 140.6250 |   3.82 MB |
| CalinskiHarabaszScore | 1000000 | 15.29 ms | 3.819 ms | 0.209 ms | 140.6250 | 140.6250 | 140.6250 |   3.82 MB |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.PersistenceBenchmarks-report-github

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

| Method                 | Mean      | Error      | StdDev    | Gen0     | Gen1     | Gen2     | Allocated   |
|----------------------- |----------:|-----------:|----------:|---------:|---------:|---------:|------------:|
| VocabTxt               |  2.702 ms |  0.8435 ms | 0.0462 ms | 117.1875 | 109.3750 |  35.1563 |  3711.59 KB |
| TokenizerJsonWordPiece |  6.827 ms |  6.2759 ms | 0.3440 ms | 203.1250 | 195.3125 |  54.6875 |  5852.31 KB |
| TokenizerJsonUnigram   |  6.154 ms |  1.0961 ms | 0.0601 ms | 109.3750 | 101.5625 |  39.0625 |  4748.93 KB |
| SpieceModel            |  3.025 ms |  2.2710 ms | 0.1245 ms | 117.1875 | 113.2813 |  42.9688 |  4292.22 KB |
| TfidfSave              |  1.012 ms |  0.4159 ms | 0.0228 ms |  21.4844 |  15.6250 |  15.6250 |  2137.05 KB |
| TfidfLoad              |  2.871 ms |  0.4547 ms | 0.0249 ms |  89.8438 |  85.9375 |  27.3438 |  2921.38 KB |
| EmbeddingIndexSave     |  2.388 ms |  0.7671 ms | 0.0420 ms | 277.3438 | 273.4375 | 273.4375 | 20349.94 KB |
| EmbeddingIndexLoad     |  5.553 ms |  2.0647 ms | 0.1132 ms | 179.6875 | 148.4375 | 117.1875 | 16094.44 KB |
| EmbeddingIndexSaveFile | 72.957 ms | 14.0490 ms | 0.7701 ms |        - |        - |        - |   323.53 KB |
| EmbeddingIndexLoadGzip | 46.713 ms |  3.5341 ms | 0.1937 ms |        - |        - |        - |  16095.2 KB |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.PrecompiledNormalizerBenchmarks-report-github

_As of 2026-11-17, measured at commit `e501d10d5f1f806836c305d556184ea4d8a7e60a`._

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

| Method             | Mean     | Error     | StdDev   | Gen0     | Allocated |
|------------------- |---------:|----------:|---------:|---------:|----------:|
| NormalizeDocuments | 14.61 ms |  0.323 ms | 0.018 ms | 109.3750 |   2.75 MB |
| EncodeDocuments    | 71.52 ms | 11.175 ms | 0.613 ms | 375.0000 |  10.74 MB |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.PrincipalComponentVarianceBenchmarks-report-github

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

| Method                     | Shape   | Mean        | Error        | StdDev    | Ratio | RatioSD | Gen0     | Gen1     | Gen2     | Allocated | Alloc Ratio |
|--------------------------- |-------- |------------:|-------------:|----------:|------:|--------:|---------:|---------:|---------:|----------:|------------:|
| **Lodestar_ExplainedVariance** | **100x200** | **4,865.94 μs** | **1,018.933 μs** | **55.851 μs** |  **1.00** |    **0.01** |  **46.8750** |  **46.8750** |  **46.8750** | **318.35 KB** |        **1.00** |
| NumFlat_Pca                | 100x200 | 9,791.27 μs |   571.616 μs | 31.332 μs |  2.01 |    0.02 | 187.5000 | 187.5000 | 187.5000 | 628.54 KB |        1.97 |
|                            |         |             |              |           |       |         |          |          |          |           |             |
| **Lodestar_ExplainedVariance** | **2000x10** |    **76.86 μs** |    **10.724 μs** |  **0.588 μs** |  **1.00** |    **0.01** |   **0.1221** |        **-** |        **-** |   **2.45 KB** |        **1.00** |
| NumFlat_Pca                | 2000x10 |   102.16 μs |    11.353 μs |  0.622 μs |  1.33 |    0.01 |        - |        - |        - |   1.94 KB |        0.79 |
|                            |         |             |              |           |       |         |          |          |          |           |             |
| **Lodestar_ExplainedVariance** | **2000x50** | **1,693.27 μs** |   **813.263 μs** | **44.578 μs** |  **1.00** |    **0.03** |   **1.9531** |        **-** |        **-** |  **42.14 KB** |        **1.00** |
| NumFlat_Pca                | 2000x50 | 1,592.97 μs |   232.591 μs | 12.749 μs |  0.94 |    0.02 |   1.9531 |        - |        - |  40.06 KB |        0.95 |
|                            |         |             |              |           |       |         |          |          |          |           |             |
| **Lodestar_ExplainedVariance** | **200x10**  |    **13.83 μs** |     **2.802 μs** |  **0.154 μs** |  **1.00** |    **0.01** |   **0.1373** |        **-** |        **-** |   **2.45 KB** |        **1.00** |
| NumFlat_Pca                | 200x10  |    15.69 μs |     0.536 μs |  0.029 μs |  1.13 |    0.01 |   0.0916 |        - |        - |   1.94 KB |        0.79 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.ProcessExtractBenchmarks-report-github

_As of 2026-11-17, measured at commit `e501d10d5f1f806836c305d556184ea4d8a7e60a`._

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

| Method     | Limit | Mean     | Error     | StdDev    | Ratio | Allocated | Alloc Ratio |
|----------- |------ |---------:|----------:|----------:|------:|----------:|------------:|
| **Extract**    | **1**     | **7.293 ms** | **0.3213 ms** | **0.0176 ms** |  **1.00** |     **118 B** |        **1.00** |
| ExtractOne | 1     | 7.098 ms | 1.0437 ms | 0.0572 ms |  0.97 |         - |        0.00 |
|            |       |          |           |           |       |           |             |
| **Extract**    | **5**     | **8.208 ms** | **1.5779 ms** | **0.0865 ms** |  **1.00** |     **220 B** |        **1.00** |
| ExtractOne | 5     | 7.104 ms | 0.7397 ms | 0.0405 ms |  0.87 |         - |        0.00 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.QgramBenchmarks-report-github

_As of 2026-11-19, measured at commit `9336c7aaf27dfc658cb7d852f6b6e5d7d7b89264`._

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

| Method            | Q | Element   | Mean     | Error     | StdDev    | Gen0   | Allocated |
|------------------ |-- |---------- |---------:|----------:|----------:|-------:|----------:|
| **JaccardSimilarity** | **1** | **Utf16Unit** | **4.768 μs** | **0.3152 μs** | **0.0173 μs** | **0.0076** |     **192 B** |
| **JaccardSimilarity** | **1** | **CodePoint** | **4.009 μs** | **1.5858 μs** | **0.0869 μs** | **0.0076** |     **192 B** |
| **JaccardSimilarity** | **3** | **Utf16Unit** | **5.854 μs** | **0.3659 μs** | **0.0201 μs** | **0.0076** |     **192 B** |
| **JaccardSimilarity** | **3** | **CodePoint** | **4.874 μs** | **2.1363 μs** | **0.1171 μs** | **0.0076** |     **192 B** |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.RankingMetricsBenchmarks-report-github

_As of 2026-11-17, measured at commit `e501d10d5f1f806836c305d556184ea4d8a7e60a`._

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

| Method                            | Rows   | Mean      | Error      | StdDev    | Gen0    | Gen1    | Gen2    | Allocated |
|---------------------------------- |------- |----------:|-----------:|----------:|--------:|--------:|--------:|----------:|
| NdcgTieAveraged                   | 100000 | 32.823 ms |  5.5594 ms | 0.3047 ms |       - |       - |       - |  800342 B |
| NdcgIgnoringTies                  | 100000 | 29.749 ms |  0.5322 ms | 0.0292 ms |       - |       - |       - |  800319 B |
| DcgTieAveraged                    | 100000 | 19.508 ms | 12.6956 ms | 0.6959 ms |       - |       - |       - |  800319 B |
| ReciprocalRankScore               | 100000 | 15.235 ms |  0.9328 ms | 0.0511 ms |       - |       - |       - |     180 B |
| CoverageErrorScore                | 100000 |  6.478 ms |  0.6804 ms | 0.0373 ms | 15.6250 | 15.6250 | 15.6250 |  800040 B |
| LabelRankingAveragePrecisionScore | 100000 | 53.235 ms |  0.6748 ms | 0.0370 ms |       - |       - |       - |         - |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.RatcliffObershelpBenchmarks-report-github

_As of 2026-11-19, measured at commit `9336c7aaf27dfc658cb7d852f6b6e5d7d7b89264`._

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

| Method                   | Length | Mean         | Error         | StdDev      | Ratio | RatioSD | Allocated | Alloc Ratio |
|------------------------- |------- |-------------:|--------------:|------------:|------:|--------:|----------:|------------:|
| **Similarity_Containment**   | **64**     |     **375.1 ns** |      **31.39 ns** |     **1.72 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Similarity_NearDuplicate | 64     |   6,059.2 ns |     553.83 ns |    30.36 ns | 16.15 |    0.09 |         - |          NA |
|                          |        |              |               |             |       |         |           |             |
| **Similarity_Containment**   | **512**    |  **22,779.6 ns** |     **995.95 ns** |    **54.59 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| Similarity_NearDuplicate | 512    | 736,186.8 ns | 159,391.85 ns | 8,736.81 ns | 32.32 |    0.34 |         - |          NA |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.RegressionMetricsBenchmarks-report-github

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

| Method   | Samples | Mean        | Error        | StdDev    | Gen0     | Gen1     | Gen2     | Allocated |
|--------- |-------- |------------:|-------------:|----------:|---------:|---------:|---------:|----------:|
| **Mse**      | **100000**  |    **30.66 μs** |    **12.124 μs** |  **0.665 μs** |        **-** |        **-** |        **-** |         **-** |
| Mae      | 100000  |    29.09 μs |     5.562 μs |  0.305 μs |        - |        - |        - |         - |
| R2Score  | 100000  |    75.72 μs |    17.849 μs |  0.978 μs |        - |        - |        - |      64 B |
| MedianAe | 100000  |   293.36 μs |   110.063 μs |  6.033 μs | 199.7070 | 199.7070 | 199.7070 |  800186 B |
| **Mse**      | **1000000** |   **317.54 μs** |   **123.314 μs** |  **6.759 μs** |        **-** |        **-** |        **-** |         **-** |
| Mae      | 1000000 |   307.05 μs |    41.475 μs |  2.273 μs |        - |        - |        - |         - |
| R2Score  | 1000000 |   779.73 μs |    72.614 μs |  3.980 μs |        - |        - |        - |      65 B |
| MedianAe | 1000000 | 4,882.24 μs | 1,172.630 μs | 64.276 μs | 320.3125 | 320.3125 | 320.3125 | 8000269 B |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.RobustScalerSparseBenchmarks-report-github

_As of 2026-12-02, measured at commit `ee55277ce346b53065b27c3a55c6aca503d06dd9`._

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

### Lodestar.Text.Benchmarks.ScalerIncumbentBenchmarks-report-github

_As of 2026-12-04, measured at commit `5542ac6947e0011e235671636556a9d30d2c86cb`._

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]     : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX-512F+CD+BW+DQ+VL+VBMI
  Job-OCBPTA : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX-512F+CD+BW+DQ+VL+VBMI
  ShortRun   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX-512F+CD+BW+DQ+VL+VBMI

LaunchCount=1
```

<!-- markdownlint-disable MD060 -->

| Method                            | Job        | InvocationCount | IterationCount | RunStrategy | UnrollFactor | WarmupCount | RowCount | Mean          | Error          | StdDev        | Median        | Ratio | RatioSD | Gen0     | Gen1     | Gen2     | Allocated | Alloc Ratio |
|---------------------------------- |----------- |---------------- |--------------- |------------ |------------- |------------ |--------- |--------------:|---------------:|--------------:|--------------:|------:|--------:|---------:|---------:|---------:|----------:|------------:|
| **Lodestar_MinMax**                   | **Job-OCBPTA** | **1**               | **20**             | **Throughput**  | **1**            | **5**           | **1000**     |     **52.394 μs** |      **0.8530 μs** |     **0.8378 μs** |     **52.133 μs** |  **1.00** |    **0.02** |        **-** |        **-** |        **-** |   **81632 B** |        **1.00** |
| Lodestar_MaxAbs                   | Job-OCBPTA | 1               | 20             | Throughput  | 1            | 5           | 1000     |     57.033 μs |      0.8107 μs |     0.8675 μs |     56.766 μs |  1.09 |    0.02 |        - |        - |        - |   81096 B |        0.99 |
| Lodestar_Robust                   | Job-OCBPTA | 1               | 20             | Throughput  | 1            | 5           | 1000     |  1,223.023 μs |     28.6081 μs |    31.7979 μs |  1,221.968 μs | 23.35 |    0.69 |        - |        - |        - |  161016 B |        1.97 |
| Lodestar_Standard                 | Job-OCBPTA | 1               | 20             | Throughput  | 1            | 5           | 1000     |     56.864 μs |      3.4314 μs |     3.5238 μs |     56.490 μs |  1.09 |    0.07 |        - |        - |        - |   81560 B |        1.00 |
| Lodestar_Standard_SparseFit       | Job-OCBPTA | 1               | 20             | Throughput  | 1            | 5           | 1000     |     33.016 μs |      2.1659 μs |     2.1272 μs |     32.715 μs |  0.63 |    0.04 |        - |        - |        - |         - |        0.00 |
| Lodestar_MaxAbs_SparseFit         | Job-OCBPTA | 1               | 20             | Throughput  | 1            | 5           | 1000     |     37.641 μs |      2.4247 μs |     2.4900 μs |     36.916 μs |  0.72 |    0.05 |        - |        - |        - |         - |        0.00 |
| Lodestar_MaxAbs_SparseClip        | Job-OCBPTA | 1               | 20             | Throughput  | 1            | 5           | 1000     |     50.574 μs |      3.6988 μs |     3.6327 μs |     49.415 μs |  0.97 |    0.07 |        - |        - |        - |   27856 B |        0.34 |
| MlNet_NormalizeMinMax_Fit         | Job-OCBPTA | 1               | 20             | Throughput  | 1            | 5           | 1000     |    190.339 μs |     11.1257 μs |    12.8124 μs |    183.853 μs |  3.63 |    0.24 |        - |        - |        - |    9528 B |        0.12 |
| MlNet_NormalizeMinMax_Read        | Job-OCBPTA | 1               | 20             | Throughput  | 1            | 5           | 1000     |  1,245.610 μs |    109.4373 μs |   117.0967 μs |  1,228.722 μs | 23.78 |    2.21 |        - |        - |        - |  333272 B |        4.08 |
| MlNet_NormalizeRobustScaling_Read | Job-OCBPTA | 1               | 20             | Throughput  | 1            | 5           | 1000     |  3,117.922 μs |    157.9807 μs |   175.5952 μs |  3,049.791 μs | 59.52 |    3.39 |        - |        - |        - |  461960 B |        5.66 |
|                                   |            |                 |                |             |              |             |          |               |                |               |               |       |         |          |          |          |           |             |
| Lodestar_MinMax                   | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |     23.803 μs |      2.1401 μs |     0.1173 μs |     23.856 μs |  1.00 |    0.01 |   4.7913 |        - |        - |   80896 B |       1.000 |
| Lodestar_MaxAbs                   | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |     23.378 μs |      2.7145 μs |     0.1488 μs |     23.375 μs |  0.98 |    0.01 |   4.7607 |        - |        - |   80336 B |       0.993 |
| Lodestar_Robust                   | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |    296.500 μs |     26.2699 μs |     1.4399 μs |    296.502 μs | 12.46 |    0.07 |   9.2773 |        - |        - |  160616 B |       1.985 |
| Lodestar_Standard                 | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |     28.902 μs |     14.2595 μs |     0.7816 μs |     28.457 μs |  1.21 |    0.03 |   4.7913 |        - |        - |   80824 B |       0.999 |
| Lodestar_Standard_SparseFit       | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |      5.487 μs |      1.3141 μs |     0.0720 μs |      5.469 μs |  0.23 |    0.00 |   0.0458 |        - |        - |     824 B |       0.010 |
| Lodestar_MaxAbs_SparseFit         | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |      3.843 μs |      0.7658 μs |     0.0420 μs |      3.828 μs |  0.16 |    0.00 |   0.0191 |        - |        - |     376 B |       0.005 |
| Lodestar_MaxAbs_SparseClip        | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |      5.668 μs |      0.6350 μs |     0.0348 μs |      5.678 μs |  0.24 |    0.00 |   1.6174 |   0.1144 |        - |   27120 B |       0.335 |
| MlNet_NormalizeMinMax_Fit         | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |  1,741.509 μs |  5,030.6609 μs |   275.7475 μs |  1,731.032 μs | 73.17 |   10.04 | 166.7480 |   7.3242 |        - | 2791640 B |      34.509 |
| MlNet_NormalizeMinMax_Read        | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |    714.455 μs |  2,461.1069 μs |   134.9016 μs |    685.476 μs | 30.02 |    4.91 |  39.0625 |   1.9531 |        - |  658502 B |       8.140 |
| MlNet_NormalizeRobustScaling_Read | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |  1,015.107 μs |    886.0879 μs |    48.5695 μs |  1,022.669 μs | 42.65 |    1.78 |  35.1563 |        - |        - |  625487 B |       7.732 |
|                                   |            |                 |                |             |              |             |          |               |                |               |               |       |         |          |          |          |           |             |
| **Lodestar_MinMax**                   | **Job-OCBPTA** | **1**               | **20**             | **Throughput**  | **1**            | **5**           | **20000**    |    **935.023 μs** |     **13.5235 μs** |    **15.5736 μs** |    **931.568 μs** |  **1.00** |    **0.02** |        **-** |        **-** |        **-** | **1601632 B** |       **1.000** |
| Lodestar_MaxAbs                   | Job-OCBPTA | 1               | 20             | Throughput  | 1            | 5           | 20000    |    938.447 μs |     15.3171 μs |    17.6392 μs |    939.370 μs |  1.00 |    0.02 |        - |        - |        - | 1600808 B |       0.999 |
| Lodestar_Robust                   | Job-OCBPTA | 1               | 20             | Throughput  | 1            | 5           | 20000    | 16,330.093 μs |  6,083.3531 μs | 7,005.5985 μs | 11,378.106 μs | 17.47 |    7.32 |        - |        - |        - | 3201352 B |       1.999 |
| Lodestar_Standard                 | Job-OCBPTA | 1               | 20             | Throughput  | 1            | 5           | 20000    |  1,002.448 μs |     13.7068 μs |    14.6661 μs |    995.701 μs |  1.07 |    0.02 |        - |        - |        - | 1601560 B |       1.000 |
| Lodestar_Standard_SparseFit       | Job-OCBPTA | 1               | 20             | Throughput  | 1            | 5           | 20000    |    257.510 μs |      5.4597 μs |     6.2874 μs |    254.495 μs |  0.28 |    0.01 |        - |        - |        - |         - |       0.000 |
| Lodestar_MaxAbs_SparseFit         | Job-OCBPTA | 1               | 20             | Throughput  | 1            | 5           | 20000    |    213.332 μs |      4.9678 μs |     5.3155 μs |    212.000 μs |  0.23 |    0.01 |        - |        - |        - |         - |       0.000 |
| Lodestar_MaxAbs_SparseClip        | Job-OCBPTA | 1               | 20             | Throughput  | 1            | 5           | 20000    |    261.182 μs |      6.2328 μs |     6.9277 μs |    258.767 μs |  0.28 |    0.01 |        - |        - |        - |  559752 B |       0.349 |
| MlNet_NormalizeMinMax_Fit         | Job-OCBPTA | 1               | 20             | Throughput  | 1            | 5           | 20000    |  2,783.846 μs |     14.1164 μs |    15.6904 μs |  2,783.081 μs |  2.98 |    0.05 |        - |        - |        - |    9528 B |       0.006 |
| MlNet_NormalizeMinMax_Read        | Job-OCBPTA | 1               | 20             | Throughput  | 1            | 5           | 20000    | 12,001.321 μs |  2,705.9156 μs | 3,007.6180 μs | 13,090.533 μs | 12.84 |    3.14 |        - |        - |        - |  521544 B |       0.326 |
| MlNet_NormalizeRobustScaling_Read | Job-OCBPTA | 1               | 20             | Throughput  | 1            | 5           | 20000    | 13,326.690 μs |    168.0739 μs |   179.8372 μs | 13,289.210 μs | 14.26 |    0.30 |        - |        - |        - | 4278624 B |       2.671 |
|                                   |            |                 |                |             |              |             |          |               |                |               |               |       |         |          |          |          |           |             |
| Lodestar_MinMax                   | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |    776.212 μs |    582.7500 μs |    31.9425 μs |    788.226 μs |  1.00 |    0.05 | 332.0313 | 332.0313 | 332.0313 | 1601971 B |       1.000 |
| Lodestar_MaxAbs                   | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |    593.718 μs |    267.1002 μs |    14.6407 μs |    589.611 μs |  0.77 |    0.03 | 332.0313 | 332.0313 | 332.0313 | 1600552 B |       0.999 |
| Lodestar_Robust                   | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    | 10,671.871 μs |  2,338.9918 μs |   128.2080 μs | 10,600.056 μs | 13.76 |    0.52 | 890.6250 | 890.6250 | 890.6250 | 3201205 B |       1.998 |
| Lodestar_Standard                 | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |    685.990 μs |    203.4478 μs |    11.1517 μs |    681.439 μs |  0.88 |    0.03 | 332.0313 | 332.0313 | 332.0313 | 1601040 B |       0.999 |
| Lodestar_Standard_SparseFit       | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |    115.402 μs |     54.3207 μs |     2.9775 μs |    115.273 μs |  0.15 |    0.01 |        - |        - |        - |     824 B |       0.001 |
| Lodestar_MaxAbs_SparseFit         | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |     76.913 μs |     58.4751 μs |     3.2052 μs |     75.643 μs |  0.10 |    0.01 |        - |        - |        - |     376 B |       0.000 |
| Lodestar_MaxAbs_SparseClip        | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |    164.986 μs |     30.0675 μs |     1.6481 μs |    164.930 μs |  0.21 |    0.01 | 118.8965 | 114.0137 | 114.0137 |  559957 B |       0.350 |
| MlNet_NormalizeMinMax_Fit         | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |    902.770 μs |  1,405.2525 μs |    77.0266 μs |    899.428 μs |  1.16 |    0.10 |  41.0156 |   6.8359 |        - |  702655 B |       0.439 |
| MlNet_NormalizeMinMax_Read        | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |  5,813.722 μs | 66,434.9035 μs | 3,641.5213 μs |  5,534.479 μs |  7.50 |    4.08 |  31.2500 |        - |        - |  529444 B |       0.330 |
| MlNet_NormalizeRobustScaling_Read | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    | 11,758.168 μs |  2,460.3336 μs |   134.8592 μs | 11,726.570 μs | 15.17 |    0.57 | 250.0000 | 140.6250 |        - | 4325830 B |       2.700 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.SentencePieceBpeLineageBenchmarks-report-github

_As of 2026-11-17, measured at commit `e501d10d5f1f806836c305d556184ea4d8a7e60a`._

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

| Method          | Model   | Mean     | Error   | StdDev  | Gen0      | Allocated |
|---------------- |-------- |---------:|--------:|--------:|----------:|----------:|
| **EncodeDocuments** | **Llama2**  | **147.4 ms** | **6.55 ms** | **0.36 ms** | **1500.0000** |  **37.05 MB** |
| **EncodeDocuments** | **Mistral** | **141.5 ms** | **7.07 ms** | **0.39 ms** | **1500.0000** |  **37.03 MB** |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.SilhouetteBenchmarks-report-github

_As of 2026-11-19, measured at commit `9336c7aaf27dfc658cb7d852f6b6e5d7d7b89264`._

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

| Method    | Samples | Mean      | Error     | StdDev   | Gen0    | Gen1    | Gen2    | Allocated |
|---------- |-------- |----------:|----------:|---------:|--------:|--------:|--------:|----------:|
| **PerSample** | **2000**    |  **27.27 ms** |  **0.070 ms** | **0.004 ms** | **31.2500** | **31.2500** | **31.2500** | **148.75 KB** |
| **PerSample** | **5000**    | **196.83 ms** | **56.096 ms** | **3.075 ms** |       **-** |       **-** |       **-** |  **371.6 KB** |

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

| Method                 | Mean           | Error           | StdDev       | Gen0     | Gen1     | Gen2     | Allocated  |
|----------------------- |---------------:|----------------:|-------------:|---------:|---------:|---------:|-----------:|
| CountSaveAsync         |       603.5 ns |       100.90 ns |      5.53 ns |   0.3262 |   0.0057 |        - |     5464 B |
| TfidfSaveAsync         |       729.3 ns |       179.03 ns |      9.81 ns |   0.3338 |        - |        - |     5592 B |
| HashingSaveAsync       |       585.6 ns |        91.77 ns |      5.03 ns |   0.3281 |   0.0057 |        - |     5496 B |
| IndexSaveAsync         |       207.8 ns |        70.13 ns |      3.84 ns |   0.0386 |        - |        - |      648 B |
| CountLoadSeekable1400K | 7,026,710.2 ns | 1,393,489.18 ns | 76,381.84 ns | 921.8750 | 898.4375 | 648.4375 | 12227103 B |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.SplitterIncumbentBenchmarks-report-github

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

| Method                          | SampleCount | Mean          | Error        | StdDev      | Ratio | RatioSD | Gen0     | Gen1     | Gen2     | Allocated  | Alloc Ratio |
|-------------------------------- |------------ |--------------:|-------------:|------------:|------:|--------:|---------:|---------:|---------:|-----------:|------------:|
| **Lodestar_KFold**                  | **10000**       |     **35.450 μs** |     **9.589 μs** |   **0.5256 μs** |  **1.00** |    **0.02** |  **16.7236** |   **4.7607** |        **-** |  **274.17 KB** |        **1.00** |
| Lodestar_StratifiedKFold        | 10000       |     97.122 μs |    44.534 μs |   2.4411 μs |  2.74 |    0.07 |  19.1650 |   7.0801 |        - |  313.77 KB |        1.14 |
| Lodestar_TrainTest              | 10000       |      2.967 μs |     1.499 μs |   0.0821 μs |  0.08 |    0.00 |   2.3956 |   0.2632 |        - |   39.19 KB |        0.14 |
| MlNet_CrossValidationSplit      | 10000       |    122.832 μs |    23.516 μs |   1.2890 μs |  3.47 |    0.05 |   2.4414 |   1.0986 |        - |   40.55 KB |        0.15 |
| MlNet_CrossValidationSplit_Read | 10000       |  2,761.131 μs |   566.704 μs |  31.0629 μs | 77.90 |    1.25 |   7.8125 |   3.9063 |        - |  149.05 KB |        0.54 |
| MlNet_TrainTestSplit            | 10000       |     21.951 μs |    16.716 μs |   0.9162 μs |  0.62 |    0.02 |   0.7629 |   0.3662 |        - |   12.55 KB |        0.05 |
| MlNet_TrainTestSplit_Read       | 10000       |    485.288 μs |    23.022 μs |   1.2619 μs | 13.69 |    0.18 |   1.9531 |   0.9766 |        - |   34.25 KB |        0.12 |
|                                 |             |               |              |             |       |         |          |          |          |            |             |
| **Lodestar_KFold**                  | **100000**      |    **710.627 μs** |   **119.233 μs** |   **6.5355 μs** |  **1.00** |    **0.01** | **376.9531** | **361.3281** | **352.5391** | **2737.94 KB** |       **1.000** |
| Lodestar_StratifiedKFold        | 100000      |  1,406.245 μs |   134.764 μs |   7.3869 μs |  1.98 |    0.02 | 546.8750 | 533.2031 | 523.4375 | 3130.53 KB |       1.143 |
| Lodestar_TrainTest              | 100000      |     59.970 μs |    37.194 μs |   2.0388 μs |  0.08 |    0.00 |  57.1289 |  57.0679 |  57.0679 |  391.17 KB |       0.143 |
| MlNet_CrossValidationSplit      | 100000      |    101.498 μs |    28.213 μs |   1.5465 μs |  0.14 |    0.00 |   1.9531 |        - |        - |   40.55 KB |       0.015 |
| MlNet_CrossValidationSplit_Read | 100000      | 23,303.414 μs | 2,023.280 μs | 110.9028 μs | 32.79 |    0.29 |        - |        - |        - |   148.7 KB |       0.054 |
| MlNet_TrainTestSplit            | 100000      |     24.690 μs |    21.810 μs |   1.1955 μs |  0.03 |    0.00 |   0.7324 |   0.2441 |        - |   12.55 KB |       0.005 |
| MlNet_TrainTestSplit_Read       | 100000      |  3,892.839 μs | 1,149.391 μs |  63.0020 μs |  5.48 |    0.09 |        - |        - |        - |   34.17 KB |       0.012 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.StopWordBenchmarks-report-github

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

| Method               | Documents | Mean       | Error       | StdDev    | Ratio | RatioSD | Gen0     | Gen1     | Gen2     | Allocated  | Alloc Ratio |
|--------------------- |---------- |-----------:|------------:|----------:|------:|--------:|---------:|---------:|---------:|-----------:|------------:|
| **Count**                | **200**       | **1,325.1 μs** |   **335.87 μs** |  **18.41 μs** |  **1.00** |    **0.02** | **115.2344** | **115.2344** | **115.2344** |  **869.91 KB** |        **1.00** |
| CountWithStopWords   | 200       |   918.8 μs |   100.80 μs |   5.53 μs |  0.69 |    0.01 |  24.4141 |   7.8125 |        - |  407.59 KB |        0.47 |
| Hashing              | 200       | 1,370.9 μs |    48.66 μs |   2.67 μs |  1.03 |    0.01 |  72.2656 |  72.2656 |  72.2656 |  554.26 KB |        0.64 |
| HashingWithStopWords | 200       | 1,120.7 μs |   188.67 μs |  10.34 μs |  0.85 |    0.01 |  15.6250 |   3.9063 |        - |  273.65 KB |        0.31 |
|                      |           |            |             |           |       |         |          |          |          |            |             |
| **Count**                | **1000**      | **6,473.6 μs** | **2,134.57 μs** | **117.00 μs** |  **1.00** |    **0.02** | **867.1875** | **867.1875** | **867.1875** | **3436.58 KB** |        **1.00** |
| CountWithStopWords   | 1000      | 4,820.3 μs |   188.15 μs |  10.31 μs |  0.74 |    0.01 | 382.8125 | 382.8125 | 382.8125 | 1660.72 KB |        0.48 |
| Hashing              | 1000      | 6,792.1 μs | 1,559.05 μs |  85.46 μs |  1.05 |    0.02 | 515.6250 | 500.0000 | 500.0000 | 2348.76 KB |        0.68 |
| HashingWithStopWords | 1000      | 5,623.7 μs |   646.12 μs |  35.42 μs |  0.87 |    0.01 | 265.6250 | 265.6250 | 265.6250 | 1139.44 KB |        0.33 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.TextRankBenchmarks-report-github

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

| Method  | Words | Mean       | Error       | StdDev    | Gen0     | Gen1     | Gen2     | Allocated  |
|-------- |------ |-----------:|------------:|----------:|---------:|---------:|---------:|-----------:|
| **Extract** | **2000**  |   **339.2 μs** |    **67.81 μs** |   **3.72 μs** |  **30.2734** |  **10.7422** |        **-** |  **499.33 KB** |
| **Extract** | **8000**  | **1,797.6 μs** |    **51.00 μs** |   **2.80 μs** | **123.0469** |  **82.0313** |  **41.0156** | **1965.54 KB** |
| **Extract** | **32000** | **7,761.3 μs** | **3,750.23 μs** | **205.56 μs** | **859.3750** | **859.3750** | **726.5625** | **7946.73 KB** |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.TokenPatternBenchmarks-report-github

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

_As of 2026-11-19, measured at commit `9336c7aaf27dfc658cb7d852f6b6e5d7d7b89264`._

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

| Method | Classes | Mean     | Error     | StdDev   | Allocated |
|------- |-------- |---------:|----------:|---------:|----------:|
| **TopTwo** | **10**      | **11.52 ms** |  **0.194 ms** | **0.011 ms** |         **-** |
| **TopTwo** | **100**     | **89.91 ms** | **24.380 ms** | **1.336 ms** |         **-** |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.TransformerIncumbentBenchmarks-report-github

_As of 2026-12-04, measured at commit `5542ac6947e0011e235671636556a9d30d2c86cb`._

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 9V45, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]     : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX-512F+CD+BW+DQ+VL+VBMI
  Job-MNTMPQ : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX-512F+CD+BW+DQ+VL+VBMI
  ShortRun   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX-512F+CD+BW+DQ+VL+VBMI

LaunchCount=1
```

<!-- markdownlint-disable MD060 -->

| Method                      | Job        | InvocationCount | IterationCount | RunStrategy | UnrollFactor | WarmupCount | RowCount | Mean          | Error         | StdDev        | Median        | Ratio  | RatioSD | Gen0     | Gen1     | Gen2     | Allocated  | Alloc Ratio |
|---------------------------- |----------- |---------------- |--------------- |------------ |------------- |------------ |--------- |--------------:|--------------:|--------------:|--------------:|-------:|--------:|---------:|---------:|---------:|-----------:|------------:|
| **Lodestar_Normalize**          | **Job-MNTMPQ** | **1**               | **20**             | **Throughput**  | **1**            | **5**           | **1000**     |     **26.142 μs** |     **0.6870 μs** |     **0.7351 μs** |     **26.275 μs** |   **1.00** |    **0.04** |        **-** |        **-** |        **-** |   **31.99 KB** |        **1.00** |
| Lodestar_Polynomial         | Job-MNTMPQ | 1               | 20             | Throughput  | 1            | 5           | 1000     |     55.845 μs |     1.5399 μs |     1.6476 μs |     56.154 μs |   2.14 |    0.09 |        - |        - |        - |  117.88 KB |        3.68 |
| Lodestar_Discretize         | Job-MNTMPQ | 1               | 20             | Throughput  | 1            | 5           | 1000     |     84.733 μs |     6.4738 μs |     7.1956 μs |     87.007 μs |   3.24 |    0.28 |        - |        - |        - |  156.99 KB |        4.91 |
| Lodestar_Discretize_64Bins  | Job-MNTMPQ | 1               | 20             | Throughput  | 1            | 5           | 1000     |    144.040 μs |    10.4526 μs |    11.6180 μs |    138.995 μs |   5.51 |    0.46 |        - |        - |        - |   31.99 KB |        1.00 |
| Lodestar_Discretize_Fit     | Job-MNTMPQ | 1               | 20             | Throughput  | 1            | 5           | 1000     |    492.197 μs |    14.1631 μs |    15.7422 μs |    486.851 μs |  18.84 |    0.79 |        - |        - |        - |    33.7 KB |        1.05 |
| Lodestar_Quantile           | Job-MNTMPQ | 1               | 20             | Throughput  | 1            | 5           | 1000     |    763.950 μs |    11.5218 μs |    12.8064 μs |    759.152 μs |  29.25 |    0.95 |        - |        - |        - |   31.99 KB |        1.00 |
| Lodestar_Quantile_Fit       | Job-MNTMPQ | 1               | 20             | Throughput  | 1            | 5           | 1000     |    533.742 μs |    16.6238 μs |    17.0714 μs |    529.706 μs |  20.43 |    0.86 |        - |        - |        - |  110.84 KB |        3.46 |
| Lodestar_Power              | Job-MNTMPQ | 1               | 20             | Throughput  | 1            | 5           | 1000     |    105.249 μs |     2.4452 μs |     2.4015 μs |    105.314 μs |   4.03 |    0.14 |        - |        - |        - |   31.71 KB |        0.99 |
| Lodestar_Power_Fit          | Job-MNTMPQ | 1               | 20             | Throughput  | 1            | 5           | 1000     |    954.925 μs |    18.4461 μs |    21.2425 μs |    949.826 μs |  36.56 |    1.30 |        - |        - |        - |  135.77 KB |        4.24 |
| Lodestar_KnnImpute          | Job-MNTMPQ | 1               | 20             | Throughput  | 1            | 5           | 1000     |  7,624.737 μs | 2,866.1995 μs | 3,300.7196 μs |  7,578.712 μs | 291.89 |  123.65 |        - |        - |        - |  103.87 KB |        3.25 |
| MlNet_NormalizeLpNorm_Read  | Job-MNTMPQ | 1               | 20             | Throughput  | 1            | 5           | 1000     |    588.707 μs |    24.4815 μs |    26.1949 μs |    595.620 μs |  22.54 |    1.16 |        - |        - |        - |  289.86 KB |        9.06 |
| MlNet_NormalizeBinning_Read | Job-MNTMPQ | 1               | 20             | Throughput  | 1            | 5           | 1000     |  1,604.564 μs |    75.8620 μs |    84.3204 μs |  1,619.524 μs |  61.43 |    3.59 |        - |        - |        - |  399.35 KB |       12.48 |
|                             |            |                 |                |             |              |             |          |               |               |               |               |        |         |          |          |          |            |             |
| Lodestar_Normalize          | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |      8.240 μs |     2.4792 μs |     0.1359 μs |      8.181 μs |   1.00 |    0.02 |   1.9073 |        - |        - |   31.27 KB |        1.00 |
| Lodestar_Polynomial         | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |     56.854 μs |    28.5193 μs |     1.5632 μs |     57.091 μs |   6.90 |    0.19 |  36.9873 |  36.9873 |  36.9873 |  117.47 KB |        3.76 |
| Lodestar_Discretize         | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |     81.017 μs |    24.1220 μs |     1.3222 μs |     80.661 μs |   9.83 |    0.20 |  49.9268 |  49.9268 |  49.9268 |  156.31 KB |        5.00 |
| Lodestar_Discretize_64Bins  | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |     46.178 μs |     4.9022 μs |     0.2687 μs |     46.092 μs |   5.61 |    0.08 |   1.8921 |        - |        - |   31.27 KB |        1.00 |
| Lodestar_Discretize_Fit     | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |     23.233 μs |     4.4690 μs |     0.2450 μs |     23.276 μs |   2.82 |    0.05 |   2.0142 |   0.0610 |        - |   33.26 KB |        1.06 |
| Lodestar_Quantile           | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |    312.194 μs |    90.6726 μs |     4.9701 μs |    310.544 μs |  37.89 |    0.75 |   1.4648 |        - |        - |   31.27 KB |        1.00 |
| Lodestar_Quantile_Fit       | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |     88.147 μs |    12.9004 μs |     0.7071 μs |     88.462 μs |  10.70 |    0.17 |   6.7139 |   1.0986 |        - |   110.1 KB |        3.52 |
| Lodestar_Power              | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |     69.081 μs |     6.3078 μs |     0.3458 μs |     69.066 μs |   8.39 |    0.12 |   1.8311 |        - |        - |   31.27 KB |        1.00 |
| Lodestar_Power_Fit          | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |    351.140 μs |    58.0397 μs |     3.1814 μs |    349.426 μs |  42.62 |    0.69 |   7.8125 |   0.4883 |        - |  134.99 KB |        4.32 |
| Lodestar_KnnImpute          | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |  4,007.676 μs |   979.6832 μs |    53.6997 μs |  4,019.054 μs | 486.46 |    8.91 |        - |        - |        - |  103.15 KB |        3.30 |
| MlNet_NormalizeLpNorm_Read  | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |    193.460 μs |   100.5193 μs |     5.5098 μs |    195.028 μs |  23.48 |    0.67 |  19.5313 |  18.5547 |        - |  311.41 KB |        9.96 |
| MlNet_NormalizeBinning_Read | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |    652.471 μs | 1,258.2700 μs |    68.9700 μs |    660.823 μs |  79.20 |    7.34 |  35.1563 |   7.8125 |        - |  553.94 KB |       17.71 |
|                             |            |                 |                |             |              |             |          |               |               |               |               |        |         |          |          |          |            |             |
| **Lodestar_Normalize**          | **Job-MNTMPQ** | **1**               | **20**             | **Throughput**  | **1**            | **5**           | **20000**    |    **335.487 μs** |     **9.1893 μs** |    **10.5824 μs** |    **333.298 μs** |   **1.00** |    **0.04** |        **-** |        **-** |        **-** |  **625.74 KB** |        **1.00** |
| Lodestar_Polynomial         | Job-MNTMPQ | 1               | 20             | Throughput  | 1            | 5           | 20000    |  1,020.762 μs |    23.9303 μs |    27.5582 μs |  1,005.839 μs |   3.05 |    0.12 |        - |        - |        - | 2344.45 KB |        3.75 |
| Lodestar_Discretize         | Job-MNTMPQ | 1               | 20             | Throughput  | 1            | 5           | 20000    |  1,969.653 μs |    35.2825 μs |    39.2164 μs |  1,962.677 μs |   5.88 |    0.21 |        - |        - |        - | 3125.46 KB |        4.99 |
| Lodestar_Discretize_64Bins  | Job-MNTMPQ | 1               | 20             | Throughput  | 1            | 5           | 20000    |  2,376.487 μs |    13.7084 μs |    15.7866 μs |  2,378.856 μs |   7.09 |    0.22 |        - |        - |        - |  625.74 KB |        1.00 |
| Lodestar_Discretize_Fit     | Job-MNTMPQ | 1               | 20             | Throughput  | 1            | 5           | 20000    |  6,821.248 μs | 2,546.0443 μs | 2,932.0284 μs |  4,701.081 μs |  20.35 |    8.56 |        - |        - |        - |  627.73 KB |        1.00 |
| Lodestar_Quantile           | Job-MNTMPQ | 1               | 20             | Throughput  | 1            | 5           | 20000    | 10,654.587 μs | 2,788.8858 μs | 3,211.6851 μs |  8,236.130 μs |  31.79 |    9.40 |        - |        - |        - |  625.74 KB |        1.00 |
| Lodestar_Quantile_Fit       | Job-MNTMPQ | 1               | 20             | Throughput  | 1            | 5           | 20000    |  9,093.448 μs | 2,207.4586 μs | 2,361.9559 μs | 10,207.605 μs |  27.13 |    6.91 |        - |        - |        - |  704.59 KB |        1.13 |
| Lodestar_Power              | Job-MNTMPQ | 1               | 20             | Throughput  | 1            | 5           | 20000    |  1,544.895 μs |    18.5744 μs |    20.6454 μs |  1,543.047 μs |   4.61 |    0.15 |        - |        - |        - |  625.74 KB |        1.00 |
| Lodestar_Power_Fit          | Job-MNTMPQ | 1               | 20             | Throughput  | 1            | 5           | 20000    | 11,051.070 μs | 1,518.3980 μs | 1,748.5894 μs | 12,127.310 μs |  32.97 |    5.19 |        - |        - |        - | 2658.92 KB |        4.25 |
| Lodestar_KnnImpute          | Job-MNTMPQ | 1               | 20             | Throughput  | 1            | 5           | 20000    |  9,361.027 μs | 2,406.2639 μs | 2,674.5559 μs | 10,596.378 μs |  27.93 |    7.83 |        - |        - |        - |  105.37 KB |        0.17 |
| MlNet_NormalizeLpNorm_Read  | Job-MNTMPQ | 1               | 20             | Throughput  | 1            | 5           | 20000    |  6,153.643 μs |   197.7015 μs |   219.7447 μs |  6,142.739 μs |  18.36 |    0.85 |        - |        - |        - |  457.82 KB |        0.73 |
| MlNet_NormalizeBinning_Read | Job-MNTMPQ | 1               | 20             | Throughput  | 1            | 5           | 20000    | 20,351.684 μs | 4,128.0115 μs | 4,753.8242 μs | 21,189.984 μs |  60.72 |   13.97 |        - |        - |        - | 2063.85 KB |        3.30 |
|                             |            |                 |                |             |              |             |          |               |               |               |               |        |         |          |          |          |            |             |
| Lodestar_Normalize          | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |    439.812 μs |    64.1717 μs |     3.5175 μs |    439.802 μs |   1.00 |    0.01 | 199.7070 | 199.7070 | 199.7070 |  625.16 KB |        1.00 |
| Lodestar_Polynomial         | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |    413.282 μs |   598.5985 μs |    32.8112 μs |    403.020 μs |   0.94 |    0.06 | 281.7383 | 281.7383 | 281.7383 | 2346.34 KB |        3.75 |
| Lodestar_Discretize         | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |  1,886.032 μs |   913.9836 μs |    50.0985 μs |  1,868.149 μs |   4.29 |    0.10 | 998.0469 | 998.0469 | 998.0469 | 3125.68 KB |        5.00 |
| Lodestar_Discretize_64Bins  | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |  1,212.587 μs |   194.3473 μs |    10.6528 μs |  1,210.028 μs |   2.76 |    0.03 | 199.2188 | 199.2188 | 199.2188 |  625.16 KB |        1.00 |
| Lodestar_Discretize_Fit     | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |  4,408.327 μs |   395.4098 μs |    21.6737 μs |  4,412.595 μs |  10.02 |    0.08 | 195.3125 | 195.3125 | 195.3125 |  627.14 KB |        1.00 |
| Lodestar_Quantile           | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |  7,732.352 μs |   719.0576 μs |    39.4140 μs |  7,739.668 μs |  17.58 |    0.14 | 187.5000 | 187.5000 | 187.5000 |  625.16 KB |        1.00 |
| Lodestar_Quantile_Fit       | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |  4,382.830 μs |   504.1009 μs |    27.6315 μs |  4,374.046 μs |   9.97 |    0.09 | 195.3125 | 195.3125 | 195.3125 |  703.99 KB |        1.13 |
| Lodestar_Power              | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |  1,696.670 μs | 1,007.6625 μs |    55.2334 μs |  1,672.040 μs |   3.86 |    0.11 | 199.2188 | 199.2188 | 199.2188 |  625.16 KB |        1.00 |
| Lodestar_Power_Fit          | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |  7,578.672 μs | 1,879.1379 μs |   103.0019 μs |  7,556.843 μs |  17.23 |    0.24 | 734.3750 | 734.3750 | 734.3750 |  2660.9 KB |        4.26 |
| Lodestar_KnnImpute          | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |  4,257.242 μs |   340.2654 μs |    18.6511 μs |  4,256.187 μs |   9.68 |    0.08 |        - |        - |        - |  104.65 KB |        0.17 |
| MlNet_NormalizeLpNorm_Read  | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |  1,390.278 μs |    52.1249 μs |     2.8571 μs |  1,390.491 μs |   3.16 |    0.02 |  27.3438 |  13.6719 |        - |  454.41 KB |        0.73 |
| MlNet_NormalizeBinning_Read | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |  7,445.326 μs | 2,950.2681 μs |   161.7141 μs |  7,355.986 μs |  16.93 |    0.34 | 234.3750 | 148.4375 | 140.6250 | 2166.65 KB |        3.47 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.VectorMathBenchmarks-report-github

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

### Lodestar.Text.Benchmarks.VectorStoreChurnBenchmarks-report-github

_As of 2026-11-19, measured at commit `9336c7aaf27dfc658cb7d852f6b6e5d7d7b89264`._

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
AMD EPYC 7763, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]     : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
  Job-OLJJDR : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
  ShortRun   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2

LaunchCount=1
```

<!-- markdownlint-disable MD060 -->

| Method           | Job        | IterationCount | RunStrategy | WarmupCount | Records | Mean         | Error        | StdDev     | Gen0   | Allocated |
|----------------- |----------- |--------------- |------------ |------------ |-------- |-------------:|-------------:|-----------:|-------:|----------:|
| **UpsertThenSearch** | **Job-OLJJDR** | **20**             | **Throughput**  | **5**           | **1000**    |     **59.62 μs** |     **0.155 μs** |   **0.159 μs** | **0.1831** |   **3.12 KB** |
| UpsertThenHybrid | Job-OLJJDR | 20             | Throughput  | 5           | 1000    |     77.44 μs |     0.178 μs |   0.190 μs | 1.2207 |  20.55 KB |
| Hybrid           | Job-OLJJDR | 20             | Throughput  | 5           | 1000    |     70.56 μs |     0.182 μs |   0.187 μs | 0.8545 |  15.52 KB |
| UpsertThenSearch | ShortRun   | 3              | Default     | 3           | 1000    |     69.25 μs |     5.761 μs |   0.316 μs | 0.1221 |   3.12 KB |
| UpsertThenHybrid | ShortRun   | 3              | Default     | 3           | 1000    |     78.31 μs |    42.750 μs |   2.343 μs | 1.2207 |  20.55 KB |
| Hybrid           | ShortRun   | 3              | Default     | 3           | 1000    |     72.84 μs |    11.359 μs |   0.623 μs | 0.8545 |  15.52 KB |
| **UpsertThenSearch** | **Job-OLJJDR** | **20**             | **Throughput**  | **5**           | **10000**   |    **602.19 μs** |     **1.362 μs** |   **1.338 μs** |      **-** |   **3.12 KB** |
| UpsertThenHybrid | Job-OLJJDR | 20             | Throughput  | 5           | 10000   |    875.76 μs |     2.830 μs |   2.907 μs | 0.9766 |  26.13 KB |
| Hybrid           | Job-OLJJDR | 20             | Throughput  | 5           | 10000   |    911.16 μs |     3.277 μs |   3.506 μs | 0.9766 |  21.14 KB |
| UpsertThenSearch | ShortRun   | 3              | Default     | 3           | 10000   |    564.46 μs |    84.152 μs |   4.613 μs |      - |   3.12 KB |
| UpsertThenHybrid | ShortRun   | 3              | Default     | 3           | 10000   |    854.32 μs |    38.536 μs |   2.112 μs | 0.9766 |  26.13 KB |
| Hybrid           | ShortRun   | 3              | Default     | 3           | 10000   |    854.25 μs |    64.772 μs |   3.550 μs | 0.9766 |  21.14 KB |
| **UpsertThenSearch** | **Job-OLJJDR** | **20**             | **Throughput**  | **5**           | **100000**  |  **8,952.54 μs** |    **66.134 μs** |  **73.508 μs** |      **-** |   **3.16 KB** |
| UpsertThenHybrid | Job-OLJJDR | 20             | Throughput  | 5           | 100000  | 13,282.48 μs |    42.446 μs |  48.881 μs |      - |  45.96 KB |
| Hybrid           | Job-OLJJDR | 20             | Throughput  | 5           | 100000  | 12,744.23 μs |    82.744 μs |  91.970 μs |      - |  41.02 KB |
| UpsertThenSearch | ShortRun   | 3              | Default     | 3           | 100000  |  9,512.02 μs | 1,053.014 μs |  57.719 μs |      - |   3.15 KB |
| UpsertThenHybrid | ShortRun   | 3              | Default     | 3           | 100000  | 13,600.15 μs | 3,816.049 μs | 209.171 μs |      - |  45.96 KB |
| Hybrid           | ShortRun   | 3              | Default     | 3           | 100000  | 12,950.00 μs | 1,727.122 μs |  94.669 μs |      - |  41.02 KB |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.VectorizerBenchmarks-report-github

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

### Lodestar.Text.Benchmarks.VectorizerIncumbentBenchmarks-report-github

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

| Method   | Documents | Mean       | Error       | StdDev     | Ratio | RatioSD | Gen0       | Gen1       | Gen2       | Allocated | Alloc Ratio |
|--------- |---------- |-----------:|------------:|-----------:|------:|--------:|-----------:|-----------:|-----------:|----------:|------------:|
| **Lodestar** | **200**       |   **2.414 ms** |   **0.1307 ms** |  **0.0072 ms** |  **1.00** |    **0.00** |   **152.3438** |   **152.3438** |   **152.3438** |   **1.78 MB** |        **1.00** |
| MlNet    | 200       |  27.382 ms |  11.2321 ms |  0.6157 ms | 11.34 |    0.22 |  7400.0000 |  7400.0000 |  7400.0000 |  28.27 MB |       15.85 |
|          |           |            |             |            |       |         |            |            |            |           |             |
| **Lodestar** | **1000**      |  **11.200 ms** |   **1.7681 ms** |  **0.0969 ms** |  **1.00** |    **0.01** |  **1500.0000** |  **1500.0000** |  **1500.0000** |   **8.11 MB** |        **1.00** |
| MlNet    | 1000      | 271.384 ms | 831.7050 ms | 45.5886 ms | 24.23 |    3.53 | 78000.0000 | 78000.0000 | 78000.0000 | 324.38 MB |       40.01 |

<!-- markdownlint-enable MD060 -->

### compare-cdist

_As of 2026-12-04, measured at commit `5542ac6947e0011e235671636556a9d30d2c86cb`._

```text
Python: {'rapidfuzz': '3.14.6', 'numpy': '2.5.5'} (py 3.12.16)
C#:     Lodestar on .NET 10.0.15
```

<!-- markdownlint-disable MD060 -->

| operation | C# ms | Py ms | wall | C# cpu | Py cpu | cpu |
|:---|---:|---:|---:|---:|---:|---:|
| cdist_ratio_n50 | 0.088 | 0.020 | 0.22x | 0.088 | 0.020 | 0.22x |
| cdist_wratio_n50 | 1.078 | 1.169 | 1.09x | 1.078 | 1.169 | 1.09x |
| cdist_ratio_varied_n50 | 0.080 | 0.016 | 0.20x | 0.080 | 0.016 | 0.20x |
| cdist_ratio_varied_cutoff90_n50 | 0.030 | 0.016 | 0.52x | 0.030 | 0.016 | 0.52x |
| cdist_ratio_n200 | 1.584 | 0.249 | 0.16x | 1.586 | 0.249 | 0.16x |
| cdist_wratio_n200 | 17.140 | 18.252 | 1.06x | 17.141 | 18.252 | 1.06x |
| cdist_ratio_varied_n200 | 1.440 | 0.190 | 0.13x | 1.440 | 0.190 | 0.13x |
| cdist_ratio_varied_cutoff90_n200 | 0.593 | 0.189 | 0.32x | 0.593 | 0.189 | 0.32x |
| cdist_ratio_n500 | 9.867 | 1.485 | 0.15x | 9.873 | 1.485 | 0.15x |
| cdist_wratio_n500 | 103.476 | 110.461 | 1.07x | 103.594 | 110.452 | 1.07x |
| cdist_ratio_varied_n500 | 8.391 | 1.114 | 0.13x | 8.451 | 1.114 | 0.13x |
| cdist_ratio_varied_cutoff90_n500 | 3.177 | 1.126 | 0.35x | 3.251 | 1.126 | 0.35x |

ratio > 1 means Lodestar is faster. cpu is the honest one on both sides:
elapsed time hides .NET's background GC threads, and numpy's BLAS
threads too -- statsmodels at 100 000 rows spends ~10x more cpu than wall.

<!-- markdownlint-enable MD060 -->

### compare-cluster-weighted

_As of 2026-12-03, measured at commit `795653b2c9ba3880d7919d7a659f77ca59d39980`._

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

_As of 2026-12-04, measured at commit `5542ac6947e0011e235671636556a9d30d2c86cb`._

```text
Python: {'lifelines': '0.30.3', 'numpy': '2.5.5'} (py 3.12.16)
C#:     Lodestar on .NET 10.0.15
```

<!-- markdownlint-disable MD060 -->

| operation | C# ms | Py ms | wall | C# cpu | Py cpu | cpu |
|:---|---:|---:|---:|---:|---:|---:|
| stratified_weighted_1000 | 0.394 | 58.894 | 149.37x | 0.394 | 58.892 | 149.39x |
| ridge_robust_1000 | 0.436 | 55.539 | 127.52x | 0.436 | 55.537 | 127.51x |
| lasso_1000 | 3.526 | 506.135 | 143.55x | 3.526 | 506.096 | 143.55x |
| ph_test_1000 | 0.070 | 10.823 | 154.60x | 0.070 | 10.822 | 154.55x |
| predict_survival_1000 | 0.017 | 0.783 | 45.37x | 0.017 | 0.783 | 45.38x |
| time_varying_1000 | 32.715 | 154.734 | 4.73x | 32.711 | 154.731 | 4.73x |
| stratified_weighted_10000 | 5.277 | 341.129 | 64.65x | 5.297 | 341.107 | 64.40x |
| ridge_robust_10000 | 5.999 | 559.354 | 93.24x | 6.137 | 559.328 | 91.14x |
| lasso_10000 | 32.451 | 3422.240 | 105.46x | 32.489 | 3421.948 | 105.33x |
| ph_test_10000 | 1.254 | 98.481 | 78.53x | 1.294 | 98.472 | 76.08x |
| predict_survival_10000 | 0.018 | 0.779 | 42.90x | 0.018 | 0.779 | 42.90x |
| time_varying_10000 | 1114.467 | 2446.161 | 2.19x | 1114.720 | 2445.832 | 2.19x |

ratio > 1 means Lodestar is faster. cpu is the honest one on both sides:
elapsed time hides .NET's background GC threads, and numpy's BLAS
threads too -- statsmodels at 100 000 rows spends ~10x more cpu than wall.

<!-- markdownlint-enable MD060 -->

### compare-cross-conformal

_As of 2026-12-03, measured at commit `795653b2c9ba3880d7919d7a659f77ca59d39980`._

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

_As of 2026-12-03, measured at commit `795653b2c9ba3880d7919d7a659f77ca59d39980`._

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

### compare-indel

_As of 2026-12-04, measured at commit `5542ac6947e0011e235671636556a9d30d2c86cb`._

```text
Python: rapidfuzz 3.14.6 (py 3.12.16)
C#:     Lodestar.Text on .NET 10.0.15 (mode Utf16Unit)
```

<!-- markdownlint-disable MD060 -->

| alphabet | length | Python ns/pair | C# ns/pair | speedup (py/C#) |
|---|---:|---:|---:|:---|
| latin | 8 | 68.9 | 11.8 | 5.85x C# faster |
| latin | 32 | 100.7 | 37.1 | 2.71x C# faster |
| latin | 128 | 263.8 | 244.2 | 1.08x C# faster |
| latin | 512 | 2924.8 | 3095.2 | 1.06x Py faster |
| cjk | 8 | 82.1 | 11.8 | 6.98x C# faster |
| cjk | 32 | 150.0 | 80.4 | 1.87x C# faster |
| cjk | 128 | 1272.9 | 800.1 | 1.59x C# faster |
| cjk | 512 | 10789.6 | 5148.3 | 2.10x C# faster |

Note: Indel is len(a)+len(b)-2*LCS on both sides, so this compares the subsequence kernels. Lodestar's is Hyyro's bit-parallel LLCS above a pattern of 8 and a rolling-row dynamic program below it (#273).

<!-- markdownlint-enable MD060 -->

### compare-iv

_As of 2026-12-03, measured at commit `795653b2c9ba3880d7919d7a659f77ca59d39980`._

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

_As of 2026-12-03, measured at commit `795653b2c9ba3880d7919d7a659f77ca59d39980`._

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

### compare-metrics

_As of 2026-12-04, measured at commit `5542ac6947e0011e235671636556a9d30d2c86cb`._

```text
Python: {'scikit-learn': '1.9.1', 'numpy': '2.5.5'} (py 3.12.16)
C#:     Lodestar on .NET 10.0.15
```

<!-- markdownlint-disable MD060 -->

| operation | C# ms | Py ms | wall | C# cpu | Py cpu | cpu |
|:---|---:|---:|---:|---:|---:|---:|
| confusion_matrix_n1000_k2 | 0.002 | 0.435 | 184.64x | 0.002 | 0.435 | 184.63x |
| accuracy_n1000_k2 | 0.000 | 0.240 | 3878.59x | 0.000 | 0.240 | 3879.03x |
| precision_recall_f1_macro_n1000_k2 | 0.002 | 0.796 | 320.29x | 0.002 | 0.796 | 320.29x |
| classification_report_n1000_k2 | 0.004 | 2.984 | 808.48x | 0.004 | 2.984 | 808.41x |
| roc_auc_binary_n1000_k2 | 0.009 | 0.831 | 97.11x | 0.009 | 0.831 | 97.12x |
| balanced_accuracy_n1000_k2 | 0.002 | 0.468 | 195.70x | 0.002 | 0.468 | 195.70x |
| matthews_n1000_k2 | 0.002 | 0.907 | 380.65x | 0.002 | 0.907 | 380.61x |
| cohen_kappa_n1000_k2 | 0.002 | 0.488 | 203.20x | 0.002 | 0.488 | 203.20x |
| mse_n1000_k2 | 0.000 | 0.130 | 420.75x | 0.000 | 0.130 | 420.75x |
| mae_n1000_k2 | 0.000 | 0.130 | 420.88x | 0.000 | 0.130 | 420.89x |
| median_ae_n1000_k2 | 0.003 | 0.129 | 45.26x | 0.003 | 0.129 | 45.26x |
| r2_n1000_k2 | 0.001 | 0.151 | 186.34x | 0.001 | 0.151 | 186.32x |
| confusion_matrix_n1000_k10 | 0.002 | 0.441 | 220.75x | 0.002 | 0.441 | 220.76x |
| accuracy_n1000_k10 | 0.000 | 0.245 | 3969.53x | 0.000 | 0.245 | 3969.49x |
| precision_recall_f1_macro_n1000_k10 | 0.002 | 0.796 | 353.26x | 0.002 | 0.796 | 353.24x |
| classification_report_n1000_k10 | 0.005 | 3.091 | 581.48x | 0.005 | 3.090 | 581.49x |
| roc_auc_ovr_macro_n1000_k10 | 0.330 | 4.491 | 13.62x | 0.330 | 4.491 | 13.61x |
| balanced_accuracy_n1000_k10 | 0.002 | 0.464 | 204.21x | 0.002 | 0.464 | 204.22x |
| matthews_n1000_k10 | 0.002 | 0.889 | 383.58x | 0.002 | 0.889 | 383.61x |
| cohen_kappa_n1000_k10 | 0.003 | 0.480 | 188.95x | 0.003 | 0.480 | 188.96x |
| mse_n1000_k10 | 0.000 | 0.125 | 409.09x | 0.000 | 0.125 | 409.10x |
| mae_n1000_k10 | 0.000 | 0.124 | 406.41x | 0.000 | 0.124 | 406.40x |
| median_ae_n1000_k10 | 0.003 | 0.127 | 45.97x | 0.003 | 0.127 | 45.97x |
| r2_n1000_k10 | 0.001 | 0.148 | 184.21x | 0.001 | 0.148 | 184.22x |
| confusion_matrix_n100000_k2 | 0.222 | 6.324 | 28.46x | 0.222 | 6.324 | 28.46x |
| accuracy_n100000_k2 | 0.006 | 2.168 | 360.56x | 0.006 | 2.167 | 360.54x |
| precision_recall_f1_macro_n100000_k2 | 0.219 | 7.513 | 34.36x | 0.219 | 7.512 | 34.36x |
| classification_report_n100000_k2 | 0.220 | 16.407 | 74.70x | 0.220 | 16.405 | 74.70x |
| roc_auc_binary_n100000_k2 | 2.176 | 16.186 | 7.44x | 2.176 | 16.185 | 7.44x |
| balanced_accuracy_n100000_k2 | 0.218 | 6.323 | 29.01x | 0.218 | 6.323 | 29.01x |
| matthews_n100000_k2 | 0.219 | 12.888 | 58.98x | 0.219 | 12.887 | 58.98x |
| cohen_kappa_n100000_k2 | 0.218 | 6.386 | 29.24x | 0.218 | 6.386 | 29.24x |
| mse_n100000_k2 | 0.030 | 0.210 | 7.02x | 0.030 | 0.210 | 7.02x |
| mae_n100000_k2 | 0.029 | 0.214 | 7.43x | 0.029 | 0.214 | 7.43x |
| median_ae_n100000_k2 | 0.324 | 1.074 | 3.31x | 0.338 | 1.074 | 3.17x |
| r2_n100000_k2 | 0.074 | 0.307 | 4.15x | 0.074 | 0.307 | 4.15x |
| confusion_matrix_n100000_k10 | 0.182 | 6.296 | 34.56x | 0.182 | 6.295 | 34.56x |
| accuracy_n100000_k10 | 0.006 | 2.169 | 355.64x | 0.006 | 2.169 | 355.62x |
| precision_recall_f1_macro_n100000_k10 | 0.182 | 7.849 | 43.08x | 0.182 | 7.848 | 43.08x |
| classification_report_n100000_k10 | 0.185 | 17.686 | 95.64x | 0.185 | 17.684 | 95.64x |
| roc_auc_ovr_macro_n100000_k10 | 14.355 | 133.451 | 9.30x | 14.354 | 133.436 | 9.30x |
| balanced_accuracy_n100000_k10 | 0.182 | 6.278 | 34.53x | 0.182 | 6.277 | 34.53x |
| matthews_n100000_k10 | 0.182 | 13.135 | 72.32x | 0.182 | 13.135 | 72.31x |
| cohen_kappa_n100000_k10 | 0.181 | 6.325 | 35.02x | 0.181 | 6.324 | 35.02x |
| mse_n100000_k10 | 0.030 | 0.210 | 6.98x | 0.030 | 0.210 | 6.98x |
| mae_n100000_k10 | 0.029 | 0.215 | 7.38x | 0.029 | 0.215 | 7.38x |
| median_ae_n100000_k10 | 0.360 | 1.084 | 3.01x | 0.394 | 1.083 | 2.75x |
| r2_n100000_k10 | 0.076 | 0.305 | 4.04x | 0.076 | 0.305 | 4.04x |
| confusion_matrix_n1000000_k2 | 2.243 | 60.932 | 27.17x | 2.243 | 60.859 | 27.14x |
| accuracy_n1000000_k2 | 0.079 | 20.233 | 257.20x | 0.079 | 20.231 | 257.24x |
| precision_recall_f1_macro_n1000000_k2 | 2.234 | 68.227 | 30.54x | 2.234 | 68.005 | 30.44x |
| classification_report_n1000000_k2 | 2.237 | 137.089 | 61.28x | 2.237 | 137.076 | 61.28x |
| roc_auc_binary_n1000000_k2 | 38.138 | 187.793 | 4.92x | 38.137 | 187.781 | 4.92x |
| balanced_accuracy_n1000000_k2 | 2.248 | 61.539 | 27.38x | 2.248 | 61.436 | 27.33x |
| matthews_n1000000_k2 | 2.218 | 123.829 | 55.83x | 2.218 | 123.817 | 55.83x |
| cohen_kappa_n1000000_k2 | 2.226 | 61.256 | 27.52x | 2.225 | 61.250 | 27.52x |
| mse_n1000000_k2 | 0.308 | 0.965 | 3.13x | 0.308 | 0.964 | 3.13x |
| mae_n1000000_k2 | 0.300 | 1.667 | 5.55x | 0.300 | 1.663 | 5.54x |
| median_ae_n1000000_k2 | 3.541 | 9.801 | 2.77x | 3.691 | 9.800 | 2.65x |
| r2_n1000000_k2 | 0.751 | 1.581 | 2.11x | 0.751 | 1.580 | 2.11x |
| confusion_matrix_n1000000_k10 | 1.791 | 61.212 | 34.17x | 1.791 | 61.177 | 34.15x |
| accuracy_n1000000_k10 | 0.074 | 20.273 | 273.77x | 0.074 | 20.268 | 273.73x |
| precision_recall_f1_macro_n1000000_k10 | 1.810 | 71.254 | 39.36x | 1.810 | 71.250 | 39.36x |
| classification_report_n1000000_k10 | 1.818 | 150.880 | 83.01x | 1.817 | 150.859 | 83.01x |
| balanced_accuracy_n1000000_k10 | 1.795 | 60.627 | 33.78x | 1.795 | 60.565 | 33.75x |
| matthews_n1000000_k10 | 1.819 | 128.014 | 70.36x | 1.819 | 128.011 | 70.36x |
| cohen_kappa_n1000000_k10 | 1.816 | 60.457 | 33.29x | 1.816 | 60.451 | 33.29x |
| mse_n1000000_k10 | 0.302 | 0.885 | 2.93x | 0.302 | 0.883 | 2.92x |
| mae_n1000000_k10 | 0.291 | 1.493 | 5.12x | 0.291 | 1.489 | 5.11x |
| median_ae_n1000000_k10 | 3.226 | 9.768 | 3.03x | 3.313 | 9.767 | 2.95x |
| r2_n1000000_k10 | 0.750 | 1.626 | 2.17x | 0.750 | 1.624 | 2.17x |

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

_As of 2026-12-03, measured at commit `795653b2c9ba3880d7919d7a659f77ca59d39980`._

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

_As of 2026-12-03, measured at commit `795653b2c9ba3880d7919d7a659f77ca59d39980`._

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

_As of 2026-12-03, measured at commit `795653b2c9ba3880d7919d7a659f77ca59d39980`._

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

### compare-persistence

_As of 2026-12-04, measured at commit `5542ac6947e0011e235671636556a9d30d2c86cb`._

```text
Python: {'tokenizers': '0.23.3', 'sentencepiece': '0.2.3', 'scikit-learn': '1.9.1', 'numpy': '2.5.5'} (py 3.12.16)
C#:     Lodestar on .NET 10.0.15
```

<!-- markdownlint-disable MD060 -->

| operation | C# ms | Py ms | wall | C# cpu | Py cpu | cpu | C# bytes | Py bytes |
|:---|---:|---:|---:|---:|---:|---:|---:|---:|
| vocab_txt | 3.620 | 5.362 | 1.48x | 3.829 | 5.361 | 1.40x | 228,891 | 228,891 |
| tokenizer_json_wordpiece | 7.065 | 9.443 | 1.34x | 7.290 | 9.442 | 1.30x | 706,526 | 706,526 |
| tokenizer_json_unigram | 7.095 | 32.081 | 4.52x | 7.165 | 32.081 | 4.48x | 1,990,038 | 1,990,038 |
| spiece_model | 4.024 | 9.544 | 2.37x | 4.113 | 9.543 | 2.32x | 347,061 | 347,061 |
| tfidf_save | 1.184 | 1.480 | 1.25x | 1.191 | 1.480 | 1.24x | 581,787 | 591,922 |
| tfidf_load | 3.125 | 2.499 | 0.80x | 3.303 | 2.499 | 0.76x | 581,787 | 591,922 |
| embedding_index_save | 2.254 | 0.931 | 0.41x | 2.405 | 0.931 | 0.39x | 20,589,007 | 15,360,128 |
| embedding_index_save_file | 74.586 | 54.682 | 0.73x | 8.122 | 4.234 | 0.52x | 20,589,007 | 15,360,128 |
| embedding_index_load | 3.925 | 1.021 | 0.26x | 4.234 | 1.021 | 0.24x | 20,589,007 | 15,360,128 |
| embedding_index_load_file | 4.222 | 0.468 | 0.11x | 4.643 | 0.467 | 0.10x | 20,589,007 | 15,360,128 |
| embedding_index_load_memory | 3.251 | 0.854 | 0.26x | 3.423 | 0.851 | 0.25x | 20,589,007 | 15,360,128 |
| embedding_index_ingest_npy | 2.024 | 0.862 | 0.43x | 2.137 | 0.860 | 0.40x | 15,360,128 | 15,360,128 |
| embedding_index_view_floor | 0.000 | 0.000 | 73.50x | 0.000 | 0.000 | 73.50x | 20,589,007 | 15,360,128 |
| embedding_index_save_gzip | 275.612 | 395.972 | 1.44x | 275.733 | 395.947 | 1.44x | 15,250,490 | 14,022,374 |
| embedding_index_load_gzip | 47.269 | 47.516 | 1.01x | 47.667 | 47.512 | 1.00x | 15,250,490 | 14,022,374 |

ratio > 1 means Lodestar is faster. cpu is the honest one: elapsed time
hides work .NET does on background GC threads; CPython is single-threaded.
bytes is what the row wrote or read; a results file from before #378
carries none, and the two columns then disappear rather than read zero.

<!-- markdownlint-enable MD060 -->

### compare-splitters

_As of 2026-12-04, measured at commit `5542ac6947e0011e235671636556a9d30d2c86cb`._

```text
Python: {'scikit-learn': '1.9.1', 'numpy': '2.5.5'} (py 3.12.16)
C#:     Lodestar on .NET 10.0.15
```

<!-- markdownlint-disable MD060 -->

| operation | C# ms | Py ms | wall | C# cpu | Py cpu | cpu |
|:---|---:|---:|---:|---:|---:|---:|
| kfold_n10000 | 0.038 | 0.059 | 1.53x | 0.038 | 0.059 | 1.53x |
| stratified_n10000 | 0.089 | 0.415 | 4.67x | 0.089 | 0.415 | 4.67x |
| traintest_n10000 | 0.003 | 0.098 | 33.52x | 0.003 | 0.098 | 33.52x |
| kfold_seeded_n10000 | 0.138 | 0.396 | 2.87x | 0.138 | 0.396 | 2.87x |
| stratified_seeded_n10000 | 0.184 | 0.795 | 4.32x | 0.184 | 0.795 | 4.32x |
| traintest_seeded_n10000 | 0.036 | 0.214 | 5.86x | 0.036 | 0.214 | 5.86x |
| stratified_traintest_n10000 | 0.489 | 1.414 | 2.89x | 0.489 | 1.414 | 2.89x |
| group_kfold_n10000 | 0.062 | 0.290 | 4.69x | 0.062 | 0.290 | 4.69x |
| stratified_group_kfold_n10000 | 0.126 | 13.767 | 109.22x | 0.126 | 13.766 | 109.22x |
| timeseries_n10000 | 0.000 | 0.007 | 94.55x | 0.000 | 0.007 | 94.55x |
| repeated_kfold_n10000 | 0.673 | 1.195 | 1.78x | 0.673 | 1.195 | 1.78x |
| kfold_n100000 | 0.643 | 1.747 | 2.72x | 0.737 | 1.743 | 2.36x |
| stratified_n100000 | 1.147 | 4.455 | 3.88x | 1.252 | 4.440 | 3.55x |
| traintest_n100000 | 0.156 | 0.192 | 1.23x | 0.157 | 0.192 | 1.22x |
| kfold_seeded_n100000 | 2.535 | 5.215 | 2.06x | 2.638 | 5.215 | 1.98x |
| stratified_seeded_n100000 | 3.105 | 8.396 | 2.70x | 3.235 | 8.380 | 2.59x |
| traintest_seeded_n100000 | 1.489 | 1.095 | 0.74x | 1.512 | 1.095 | 0.72x |
| stratified_traintest_n100000 | 6.158 | 14.009 | 2.28x | 6.229 | 14.009 | 2.25x |
| group_kfold_n100000 | 0.857 | 4.396 | 5.13x | 0.960 | 4.390 | 4.57x |
| stratified_group_kfold_n100000 | 1.581 | 140.005 | 88.58x | 1.706 | 139.993 | 82.05x |
| timeseries_n100000 | 0.000 | 0.028 | 361.77x | 0.000 | 0.028 | 361.78x |
| repeated_kfold_n100000 | 7.098 | 15.296 | 2.16x | 7.211 | 15.280 | 2.12x |
| kfold_n1000000 | 7.529 | 13.312 | 1.77x | 8.452 | 13.311 | 1.57x |
| stratified_n1000000 | 13.281 | 40.870 | 3.08x | 14.420 | 40.866 | 2.83x |
| traintest_n1000000 | 0.508 | 1.182 | 2.33x | 0.600 | 1.180 | 1.97x |
| kfold_seeded_n1000000 | 29.600 | 45.166 | 1.53x | 31.447 | 45.164 | 1.44x |
| stratified_seeded_n1000000 | 34.189 | 73.196 | 2.14x | 35.463 | 73.072 | 2.06x |
| traintest_seeded_n1000000 | 15.049 | 10.014 | 0.67x | 15.348 | 10.014 | 0.65x |
| stratified_traintest_n1000000 | 71.146 | 144.445 | 2.03x | 71.462 | 144.435 | 2.02x |
| group_kfold_n1000000 | 9.774 | 35.866 | 3.67x | 10.862 | 35.809 | 3.30x |
| stratified_group_kfold_n1000000 | 16.169 | 1396.665 | 86.38x | 17.090 | 1396.544 | 81.72x |
| timeseries_n1000000 | 0.000 | 0.235 | 4154.88x | 0.000 | 0.234 | 4145.18x |
| repeated_kfold_n1000000 | 78.598 | 129.238 | 1.64x | 81.228 | 129.231 | 1.59x |

ratio > 1 means Lodestar is faster. cpu is the honest one on both sides:
elapsed time hides .NET's background GC threads, and numpy's BLAS
threads too -- statsmodels at 100 000 rows spends ~10x more cpu than wall.

<!-- markdownlint-enable MD060 -->

### compare-stats

_As of 2026-12-04, measured at commit `5542ac6947e0011e235671636556a9d30d2c86cb`._

```text
Python: {'scipy': '1.18.1', 'statsmodels': '0.15.0', 'numpy': '2.5.5'} (py 3.12.16)
C#:     Lodestar on .NET 10.0.15
```

<!-- markdownlint-disable MD060 -->

| operation | C# ms | Py ms | wall | C# cpu | Py cpu | cpu |
|:---|---:|---:|---:|---:|---:|---:|
| welch_t_n1000 | 0.004 | 0.310 | 73.82x | 0.004 | 0.310 | 73.81x |
| mann_whitney_n1000 | 0.013 | 0.266 | 20.48x | 0.013 | 0.266 | 20.48x |
| chi_square_n1000 | 0.000 | 0.129 | 1356.94x | 0.000 | 0.129 | 1356.92x |
| fligner_n1000 | 0.039 | 0.285 | 7.39x | 0.039 | 0.285 | 7.39x |
| anderson_ksamp_n1000 | 0.039 | 0.163 | 4.14x | 0.039 | 0.163 | 4.14x |
| spearman_matrix_n1000 | 0.050 | 0.276 | 5.56x | 0.050 | 0.276 | 5.56x |
| pointbiserial_n1000 | 0.006 | 0.219 | 34.31x | 0.006 | 0.219 | 34.31x |
| welch_t_n10000 | 0.026 | 0.326 | 12.74x | 0.026 | 0.326 | 12.74x |
| mann_whitney_n10000 | 0.244 | 1.496 | 6.13x | 0.244 | 1.496 | 6.13x |
| chi_square_n10000 | 0.001 | 0.131 | 178.23x | 0.001 | 0.131 | 178.22x |
| fligner_n10000 | 0.653 | 1.850 | 2.83x | 0.701 | 1.850 | 2.64x |
| anderson_ksamp_n10000 | 0.985 | 2.319 | 2.35x | 1.047 | 2.319 | 2.21x |
| spearman_matrix_n10000 | 0.913 | 2.669 | 2.92x | 0.943 | 2.668 | 2.83x |
| pointbiserial_n10000 | 0.059 | 0.252 | 4.30x | 0.059 | 0.252 | 4.30x |
| welch_t_n100000 | 0.244 | 0.553 | 2.26x | 0.244 | 0.553 | 2.26x |
| mann_whitney_n100000 | 3.185 | 16.739 | 5.26x | 3.185 | 16.738 | 5.26x |
| chi_square_n100000 | 0.008 | 0.138 | 17.28x | 0.008 | 0.138 | 17.28x |
| fligner_n100000 | 7.818 | 20.271 | 2.59x | 8.184 | 20.269 | 2.48x |
| anderson_ksamp_n100000 | 8.158 | 26.014 | 3.19x | 8.400 | 26.012 | 3.10x |
| spearman_matrix_n100000 | 7.823 | 33.418 | 4.27x | 8.085 | 33.413 | 4.13x |
| pointbiserial_n100000 | 0.887 | 0.659 | 0.74x | 0.898 | 2.632 | 2.93x |

ratio > 1 means Lodestar is faster. cpu is the honest one on both sides:
elapsed time hides .NET's background GC threads, and numpy's BLAS
threads too -- statsmodels at 100 000 rows spends ~10x more cpu than wall.

<!-- markdownlint-enable MD060 -->

### compare-survival-aalen

_As of 2026-12-03, measured at commit `795653b2c9ba3880d7919d7a659f77ca59d39980`._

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

_As of 2026-12-04, measured at commit `5542ac6947e0011e235671636556a9d30d2c86cb`._

```text
Python: {'lifelines': '0.30.3', 'numpy': '2.5.5'} (py 3.12.16)
C#:     Lodestar on .NET 10.0.15
```

<!-- markdownlint-disable MD060 -->

| operation | C# ms | Py ms | wall | C# cpu | Py cpu | cpu |
|:---|---:|---:|---:|---:|---:|---:|
| logrank_wilcoxon_weighted_1000 | 0.013 | 6.388 | 483.04x | 0.013 | 6.386 | 482.95x |
| logrank_fleming_harrington_1000 | 0.019 | 9.861 | 528.57x | 0.019 | 9.861 | 528.66x |
| multigroup_1000 | 0.064 | 13.205 | 206.96x | 0.064 | 13.204 | 206.96x |
| pairwise_1000 | 0.153 | 67.954 | 445.58x | 0.153 | 67.945 | 445.53x |
| rmst_1000 | 0.051 | 514.765 | 10189.68x | 0.051 | 514.743 | 10189.61x |
| fixed_point_1000 | 0.020 | 6.988 | 344.50x | 0.020 | 6.988 | 344.51x |
| concordance_1000 | 0.026 | 4.229 | 161.04x | 0.026 | 4.229 | 161.05x |
| logrank_wilcoxon_weighted_10000 | 0.137 | 7.319 | 53.40x | 0.137 | 7.319 | 53.40x |
| logrank_fleming_harrington_10000 | 0.189 | 11.744 | 62.11x | 0.189 | 11.742 | 62.10x |
| multigroup_10000 | 1.615 | 20.253 | 12.54x | 1.619 | 20.239 | 12.50x |
| pairwise_10000 | 2.804 | 75.436 | 26.90x | 2.804 | 75.435 | 26.91x |
| rmst_10000 | 1.143 | 553.524 | 484.26x | 1.173 | 553.498 | 471.72x |
| fixed_point_10000 | 0.204 | 8.145 | 39.97x | 0.204 | 8.145 | 39.97x |
| concordance_10000 | 1.687 | 48.945 | 29.01x | 1.687 | 48.941 | 29.00x |
| logrank_wilcoxon_weighted_100000 | 2.722 | 12.280 | 4.51x | 2.795 | 12.279 | 4.39x |
| logrank_fleming_harrington_100000 | 2.728 | 19.996 | 7.33x | 2.773 | 19.955 | 7.20x |
| multigroup_100000 | 7.097 | 28.390 | 4.00x | 7.229 | 28.349 | 3.92x |
| pairwise_100000 | 29.212 | 126.059 | 4.32x | 30.281 | 126.059 | 4.16x |
| rmst_100000 | 6.196 | 209.848 | 33.87x | 6.276 | 209.828 | 33.43x |
| fixed_point_100000 | 3.065 | 15.695 | 5.12x | 3.164 | 15.693 | 4.96x |
| concordance_100000 | 21.599 | 401.794 | 18.60x | 21.770 | 401.763 | 18.45x |

ratio > 1 means Lodestar is faster. cpu is the honest one on both sides:
elapsed time hides .NET's background GC threads, and numpy's BLAS
threads too -- statsmodels at 100 000 rows spends ~10x more cpu than wall.

<!-- markdownlint-enable MD060 -->

### compare-survival-parametric

_As of 2026-12-04, measured at commit `5542ac6947e0011e235671636556a9d30d2c86cb`._

```text
Python: {'lifelines': '0.30.3', 'numpy': '2.5.5'} (py 3.12.16)
C#:     Lodestar on .NET 10.0.15
```

<!-- markdownlint-disable MD060 -->

| operation | C# ms | Py ms | wall | C# cpu | Py cpu | cpu |
|:---|---:|---:|---:|---:|---:|---:|
| weibull_1000 | 1.752 | 29.720 | 16.96x | 1.752 | 29.717 | 16.96x |
| loglogistic_left_1000 | 5.056 | 43.372 | 8.58x | 5.057 | 43.368 | 8.58x |
| lognormal_interval_1000 | 1.769 | 75.882 | 42.89x | 1.769 | 75.872 | 42.88x |
| generalized_gamma_1000 | 7.295 | 440.385 | 60.37x | 7.295 | 440.346 | 60.36x |
| weibull_aft_1000 | 3.684 | 59.583 | 16.18x | 3.684 | 59.580 | 16.17x |
| lognormal_aft_ridge_robust_1000 | 4.929 | 2131.633 | 432.43x | 4.931 | 2131.368 | 432.24x |
| loglogistic_aft_interval_1000 | 5.497 | 91.827 | 16.71x | 5.499 | 91.821 | 16.70x |
| breslow_fleming_harrington_1000 | 0.080 | 3.152 | 39.46x | 0.080 | 3.152 | 39.46x |
| kaplan_meier_left_1000 | 0.050 | 3.801 | 75.27x | 0.050 | 3.800 | 75.27x |
| weibull_10000 | 17.360 | 33.752 | 1.94x | 17.358 | 33.749 | 1.94x |
| loglogistic_left_10000 | 55.852 | 75.282 | 1.35x | 55.846 | 75.273 | 1.35x |
| lognormal_interval_10000 | 16.347 | 145.755 | 8.92x | 16.344 | 145.740 | 8.92x |
| generalized_gamma_10000 | 56.101 | 1181.293 | 21.06x | 56.096 | 1181.237 | 21.06x |
| weibull_aft_10000 | 36.882 | 64.099 | 1.74x | 36.953 | 64.094 | 1.73x |
| lognormal_aft_ridge_robust_10000 | 65.289 | 20507.523 | 314.10x | 65.287 | 20505.778 | 314.09x |
| loglogistic_aft_interval_10000 | 49.726 | 126.230 | 2.54x | 49.732 | 126.221 | 2.54x |
| breslow_fleming_harrington_10000 | 1.596 | 4.199 | 2.63x | 1.596 | 4.199 | 2.63x |
| kaplan_meier_left_10000 | 0.604 | 4.750 | 7.87x | 0.604 | 4.750 | 7.87x |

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

_As of 2026-12-03, measured at commit `795653b2c9ba3880d7919d7a659f77ca59d39980`._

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
