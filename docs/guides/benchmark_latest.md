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

_As of 2026-12-05, measured at commit `c95212c39232c1a9664512b73ef59e4f1c3b8d3e`._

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

_As of 2026-12-05, measured at commit `c95212c39232c1a9664512b73ef59e4f1c3b8d3e`._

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

_As of 2026-12-05, measured at commit `c95212c39232c1a9664512b73ef59e4f1c3b8d3e`._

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

_As of 2026-12-05, measured at commit `c95212c39232c1a9664512b73ef59e4f1c3b8d3e`._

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

_As of 2026-12-05, measured at commit `c95212c39232c1a9664512b73ef59e4f1c3b8d3e`._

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

_As of 2026-12-05, measured at commit `c95212c39232c1a9664512b73ef59e4f1c3b8d3e`._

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

_As of 2026-12-05, measured at commit `c95212c39232c1a9664512b73ef59e4f1c3b8d3e`._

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

_As of 2026-12-05, measured at commit `c95212c39232c1a9664512b73ef59e4f1c3b8d3e`._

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

_As of 2026-12-05, measured at commit `c95212c39232c1a9664512b73ef59e4f1c3b8d3e`._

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

_As of 2026-12-05, measured at commit `c95212c39232c1a9664512b73ef59e4f1c3b8d3e`._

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

_As of 2026-12-05, measured at commit `c95212c39232c1a9664512b73ef59e4f1c3b8d3e`._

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

_As of 2026-12-05, measured at commit `c95212c39232c1a9664512b73ef59e4f1c3b8d3e`._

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

_As of 2026-12-05, measured at commit `c95212c39232c1a9664512b73ef59e4f1c3b8d3e`._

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

| Method                                    | Mean      | Error     | StdDev    | Ratio | RatioSD |
|------------------------------------------ |----------:|----------:|----------:|------:|--------:|
| TruncatedSvd_Rank20                       |  7.302 ms | 0.8276 ms | 0.0454 ms |  1.00 |    0.01 |
| Nmf_Rank20                                | 56.057 ms | 2.5014 ms | 0.1371 ms |  7.68 |    0.04 |
| Nmf_Transform                             |  1.715 ms | 0.6197 ms | 0.0340 ms |  0.23 |    0.00 |
| MlNet_ProjectToPrincipalComponents_Rank20 | 11.482 ms | 0.6403 ms | 0.0351 ms |  1.57 |    0.01 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.DecompositionWidthBenchmarks-report-github

_As of 2026-12-05, measured at commit `c95212c39232c1a9664512b73ef59e4f1c3b8d3e`._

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

| Method      | Count  | Mean       | Error     | StdDev   | Allocated |
|------------ |------- |-----------:|----------:|---------:|----------:|
| **SearchTop10** | **10000**  |   **254.7 μs** |  **92.27 μs** |  **5.06 μs** |   **1.63 KB** |
| **SearchTop10** | **100000** | **3,947.1 μs** | **784.23 μs** | **42.99 μs** |   **1.63 KB** |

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

_As of 2026-12-05, measured at commit `c95212c39232c1a9664512b73ef59e4f1c3b8d3e`._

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

| Method         | Mean      | Error      | StdDev    | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|--------------- |----------:|-----------:|----------:|------:|--------:|-------:|----------:|------------:|
| Ratio          |  61.17 ns |   3.307 ns |  0.181 ns |  1.00 |    0.00 |      - |         - |          NA |
| PartialRatio   | 389.62 ns |  51.850 ns |  2.842 ns |  6.37 |    0.04 |      - |         - |          NA |
| TokenSortRatio | 440.04 ns | 176.143 ns |  9.655 ns |  7.19 |    0.14 | 0.0668 |    1120 B |          NA |
| TokenSetRatio  | 496.05 ns | 217.365 ns | 11.915 ns |  8.11 |    0.17 | 0.0534 |     896 B |          NA |
| WRatio         | 619.15 ns | 111.420 ns |  6.107 ns | 10.12 |    0.09 | 0.0668 |    1120 B |          NA |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.FuzzCodePointBenchmarks-report-github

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

| Method                    | Mean           | Error         | StdDev      | Ratio  | RatioSD | Gen0    | Gen1    | Allocated | Alloc Ratio |
|-------------------------- |---------------:|--------------:|------------:|-------:|--------:|--------:|--------:|----------:|------------:|
| Ratio_RepeatedEmoji       |  1,170.6812 μs |    27.5614 μs |   1.5107 μs |  1.000 |    0.00 |  7.8125 |       - |  160504 B |        1.00 |
| TokenSortRatio_EmojiWords |    303.9134 μs |    63.9911 μs |   3.5076 μs |  0.260 |    0.00 | 35.6445 | 13.6719 |  602664 B |        3.75 |
| WRatio_ProseAndOneEmoji   |    648.2463 μs |    40.6344 μs |   2.2273 μs |  0.554 |    0.00 | 42.9688 | 15.6250 |  720568 B |        4.49 |
| Ratio_DistinctAstral      | 49,254.1730 μs | 2,704.8164 μs | 148.2601 μs | 42.073 |    0.12 |       - |       - |  510666 B |        3.18 |
| WRatio_EmptyOperand       |      0.0000 μs |     0.0000 μs |   0.0000 μs |  0.000 |    0.00 |       - |       - |         - |        0.00 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.FuzzIncumbentBenchmarks-report-github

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

_As of 2026-12-05, measured at commit `c95212c39232c1a9664512b73ef59e4f1c3b8d3e`._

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

_As of 2026-12-05, measured at commit `c95212c39232c1a9664512b73ef59e4f1c3b8d3e`._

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

_As of 2026-12-05, measured at commit `c95212c39232c1a9664512b73ef59e4f1c3b8d3e`._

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

_As of 2026-12-05, measured at commit `c95212c39232c1a9664512b73ef59e4f1c3b8d3e`._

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

_As of 2026-12-05, measured at commit `c95212c39232c1a9664512b73ef59e4f1c3b8d3e`._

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

| Method    | Samples | Mean      | Error      | StdDev    | Allocated |
|---------- |-------- |----------:|-----------:|----------:|----------:|
| **OneVsRest** | **100000**  |  **15.54 ms** |   **1.868 ms** |  **0.102 ms** |     **304 B** |
| OneVsOne  | 100000  |  42.25 ms |  10.975 ms |  0.602 ms |  803122 B |
| **OneVsRest** | **1000000** | **374.04 ms** | **288.909 ms** | **15.836 ms** |     **304 B** |
| OneVsOne  | 1000000 | 631.46 ms | 101.126 ms |  5.543 ms | 8003184 B |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.MultilabelConfusionMatrixBenchmarks-report-github

_As of 2026-12-05, measured at commit `c95212c39232c1a9664512b73ef59e4f1c3b8d3e`._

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

_As of 2026-12-05, measured at commit `c95212c39232c1a9664512b73ef59e4f1c3b8d3e`._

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

| Method                | Mean      | Error     | StdDev    | Gen0     | Gen1     | Gen2     | Allocated |
|---------------------- |----------:|----------:|----------:|---------:|---------:|---------:|----------:|
| DaviesBouldinScore    |  6.649 ms | 1.0354 ms | 0.0568 ms | 156.2500 | 156.2500 | 156.2500 |   3.82 MB |
| CalinskiHarabaszScore | 10.159 ms | 0.5245 ms | 0.0287 ms | 156.2500 | 156.2500 | 156.2500 |   3.82 MB |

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

_As of 2026-12-05, measured at commit `c95212c39232c1a9664512b73ef59e4f1c3b8d3e`._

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

_As of 2026-12-05, measured at commit `c95212c39232c1a9664512b73ef59e4f1c3b8d3e`._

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

| Method                   | Length | Mean         | Error        | StdDev      | Ratio | RatioSD | Allocated | Alloc Ratio |
|------------------------- |------- |-------------:|-------------:|------------:|------:|--------:|----------:|------------:|
| **Similarity_Containment**   | **64**     |     **205.9 ns** |     **61.80 ns** |     **3.39 ns** |  **1.00** |    **0.02** |         **-** |          **NA** |
| Similarity_NearDuplicate | 64     |   3,058.8 ns |  2,262.06 ns |   123.99 ns | 14.86 |    0.56 |         - |          NA |
|                          |        |              |              |             |       |         |           |             |
| **Similarity_Containment**   | **512**    |  **11,876.4 ns** |  **1,222.99 ns** |    **67.04 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Similarity_NearDuplicate | 512    | 249,312.3 ns | 83,645.21 ns | 4,584.88 ns | 20.99 |    0.35 |         - |          NA |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.RegressionMetricsBenchmarks-report-github

_As of 2026-12-05, measured at commit `c95212c39232c1a9664512b73ef59e4f1c3b8d3e`._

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

| Method | Shape        | Mean     | Error    | StdDev   | Gen0    | Gen1    | Gen2    | Allocated |
|------- |------------- |---------:|---------:|---------:|--------:|--------:|--------:|----------:|
| **Fit**    | **2000x2000x20** | **14.32 ms** | **6.055 ms** | **0.332 ms** | **93.7500** | **93.7500** | **93.7500** | **367.45 KB** |
| **Fit**    | **500x20000x5**  | **31.35 ms** | **2.077 ms** | **0.114 ms** | **31.2500** | **31.2500** | **31.2500** | **414.31 KB** |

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

_As of 2026-12-05, measured at commit `c95212c39232c1a9664512b73ef59e4f1c3b8d3e`._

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

_As of 2026-12-05, measured at commit `c95212c39232c1a9664512b73ef59e4f1c3b8d3e`._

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

_As of 2026-12-05, measured at commit `c95212c39232c1a9664512b73ef59e4f1c3b8d3e`._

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

_As of 2026-12-05, measured at commit `c95212c39232c1a9664512b73ef59e4f1c3b8d3e`._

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

_As of 2026-12-05, measured at commit `c95212c39232c1a9664512b73ef59e4f1c3b8d3e`._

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

_As of 2026-12-05, measured at commit `c95212c39232c1a9664512b73ef59e4f1c3b8d3e`._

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

_As of 2026-12-05, measured at commit `c95212c39232c1a9664512b73ef59e4f1c3b8d3e`._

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

_As of 2026-12-05, measured at commit `c95212c39232c1a9664512b73ef59e4f1c3b8d3e`._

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

_As of 2026-12-05, measured at commit `c95212c39232c1a9664512b73ef59e4f1c3b8d3e`._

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

_As of 2026-12-05, measured at commit `c95212c39232c1a9664512b73ef59e4f1c3b8d3e`._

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

_As of 2026-12-05, measured at commit `c95212c39232c1a9664512b73ef59e4f1c3b8d3e`._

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
