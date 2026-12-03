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

_As of 2026-12-01, measured at commit `b0b214a25e3066486d1255474650ff982749ce19`._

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

### Lodestar.Stats.Benchmarks.DistributionIncumbentBenchmarks-report-github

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

| Method                          | Mean        | Error      | StdDev    | Ratio | Gen0   | Allocated | Alloc Ratio |
|-------------------------------- |------------:|-----------:|----------:|------:|-------:|----------:|------------:|
| Lodestar_StudentCdf             | 2,491.70 ns | 204.184 ns | 11.192 ns | 1.000 |      - |         - |          NA |
| MathNet_StudentCdf              |   294.67 ns |  12.207 ns |  0.669 ns | 0.118 |      - |         - |          NA |
| MetaNumerics_StudentCdf         |   345.98 ns |  17.039 ns |  0.934 ns | 0.139 |      - |         - |          NA |
| Lodestar_StudentQuantile        | 7,666.44 ns |   8.689 ns |  0.476 ns | 3.077 |      - |         - |          NA |
| MathNet_StudentQuantile         | 5,190.41 ns | 407.575 ns | 22.341 ns | 2.083 |      - |     112 B |          NA |
| MetaNumerics_StudentQuantile    | 1,230.46 ns |  38.617 ns |  2.117 ns | 0.494 | 0.0114 |     288 B |          NA |
| Lodestar_FisherCdf              |   926.03 ns |  39.985 ns |  2.192 ns | 0.372 |      - |         - |          NA |
| MathNet_FisherCdf               |   117.42 ns |   6.356 ns |  0.348 ns | 0.047 |      - |         - |          NA |
| MetaNumerics_FisherCdf          |   121.44 ns |   0.867 ns |  0.048 ns | 0.049 |      - |         - |          NA |
| Lodestar_FisherQuantile         | 3,234.34 ns | 492.025 ns | 26.970 ns | 1.298 |      - |         - |          NA |
| MathNet_FisherQuantile          | 2,252.24 ns | 118.215 ns |  6.480 ns | 0.904 | 0.0038 |     104 B |          NA |
| MetaNumerics_FisherQuantile     |   308.65 ns |  38.918 ns |  2.133 ns | 0.124 |      - |         - |          NA |
| Lodestar_ChiSquaredCdf          |    37.53 ns |   5.417 ns |  0.297 ns | 0.015 |      - |         - |          NA |
| MathNet_ChiSquaredCdf           |    51.34 ns |   6.389 ns |  0.350 ns | 0.021 |      - |         - |          NA |
| MetaNumerics_ChiSquaredCdf      |    69.20 ns |   1.017 ns |  0.056 ns | 0.028 |      - |         - |          NA |
| Lodestar_ChiSquaredQuantile     |   337.71 ns |  11.690 ns |  0.641 ns | 0.136 |      - |         - |          NA |
| MathNet_ChiSquaredQuantile      |   428.60 ns |  36.049 ns |  1.976 ns | 0.172 |      - |         - |          NA |
| MetaNumerics_ChiSquaredQuantile |   381.58 ns | 147.769 ns |  8.100 ns | 0.153 |      - |         - |          NA |
| Lodestar_NormalCdf              |    22.77 ns |   1.404 ns |  0.077 ns | 0.009 |      - |         - |          NA |
| MathNet_NormalCdf               |    19.30 ns |   2.034 ns |  0.111 ns | 0.008 |      - |         - |          NA |
| MetaNumerics_NormalCdf          |    56.30 ns |   0.682 ns |  0.037 ns | 0.023 |      - |         - |          NA |
| Lodestar_NormalQuantile         |    27.00 ns |   1.212 ns |  0.066 ns | 0.011 |      - |         - |          NA |
| MathNet_NormalQuantile          |    28.82 ns |   4.508 ns |  0.247 ns | 0.012 |      - |         - |          NA |
| MetaNumerics_NormalQuantile     |   159.08 ns |   0.856 ns |  0.047 ns | 0.064 |      - |         - |          NA |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.DistributionTailBenchmarks-report-github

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

| Method                     | Mean      | Error    | StdDev   | Ratio | RatioSD | Allocated | Alloc Ratio |
|--------------------------- |----------:|---------:|---------:|------:|--------:|----------:|------------:|
| ChiSquaredSfOneDf          |  30.62 ns | 3.203 ns | 0.176 ns |  1.00 |    0.01 |         - |          NA |
| ChiSquaredSfFourDf         |  13.18 ns | 2.840 ns | 0.156 ns |  0.43 |    0.00 |         - |          NA |
| ChiSquaredSfThreeDfFarTail |  37.67 ns | 5.686 ns | 0.312 ns |  1.23 |    0.01 |         - |          NA |
| ChiSquaredSfHundredDf      |  65.79 ns | 0.871 ns | 0.048 ns |  2.15 |    0.01 |         - |          NA |
| ChiSquaredSfFractionalDf   | 270.43 ns | 1.321 ns | 0.072 ns |  8.83 |    0.04 |         - |          NA |
| NormalQuantile             |  26.87 ns | 0.542 ns | 0.030 ns |  0.88 |    0.00 |         - |          NA |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.GlmBenchmarks-report-github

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

| Method              | SampleSize | Mean        | Error      | StdDev    | Ratio | RatioSD | Gen0     | Gen1     | Gen2     | Allocated  | Alloc Ratio |
|-------------------- |----------- |------------:|-----------:|----------:|------:|--------:|---------:|---------:|---------:|-----------:|------------:|
| **Poisson**             | **200**        |    **29.79 μs** |   **6.836 μs** |  **0.375 μs** |  **1.00** |    **0.02** |   **0.7324** |        **-** |        **-** |   **12.13 KB** |        **1.00** |
| PoissonWithExposure | 200        |    62.37 μs |   6.878 μs |  0.377 μs |  2.09 |    0.03 |   1.2207 |        - |        - |   20.52 KB |        1.69 |
|                     |            |             |            |           |       |         |          |          |          |            |             |
| **Poisson**             | **20000**      | **3,821.66 μs** | **214.919 μs** | **11.780 μs** |  **1.00** |    **0.00** | **328.1250** | **328.1250** | **328.1250** | **1097.73 KB** |        **1.00** |
| PoissonWithExposure | 20000      | 7,446.98 μs | 901.105 μs | 49.393 μs |  1.95 |    0.01 | 546.8750 | 546.8750 | 546.8750 | 1878.49 KB |        1.71 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.GlmPoissonBenchmarks-report-github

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

| Method | MeanCount | Mean     | Error     | StdDev  | Gen0   | Gen1   | Allocated |
|------- |---------- |---------:|----------:|--------:|-------:|-------:|----------:|
| **Fit**    | **5**         | **300.2 μs** | **142.25 μs** | **7.80 μs** | **6.3477** | **0.4883** | **110.56 KB** |
| **Fit**    | **50000**     | **296.1 μs** |   **7.74 μs** | **0.42 μs** | **6.3477** | **0.4883** | **110.56 KB** |
| **Fit**    | **5000000**   | **296.4 μs** |  **49.91 μs** | **2.74 μs** | **6.3477** | **0.4883** | **110.56 KB** |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.GlsBenchmarks-report-github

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

_As of 2026-12-01, measured at commit `b0b214a25e3066486d1255474650ff982749ce19`._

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

### Lodestar.Stats.Benchmarks.MetaNumericsStatsBenchmarks-report-github

_As of 2026-12-01, measured at commit `b0b214a25e3066486d1255474650ff982749ce19`._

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

### Lodestar.Stats.Benchmarks.MultinomialLogitBenchmarks-report-github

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

| Method   | SampleSize | Mean       | Error       | StdDev   | Ratio | RatioSD | Gen0     | Gen1     | Allocated   | Alloc Ratio |
|--------- |----------- |-----------:|------------:|---------:|------:|--------:|---------:|---------:|------------:|------------:|
| **Lodestar** | **200**        |   **136.5 μs** |     **5.23 μs** |  **0.29 μs** |  **1.00** |    **0.00** |   **0.9766** |        **-** |    **19.24 KB** |        **1.00** |
| Accord   | 200        |   917.2 μs |   110.28 μs |  6.04 μs |  6.72 |    0.04 |  88.8672 |   7.8125 |  1466.83 KB |       76.23 |
|          |            |            |             |          |       |         |          |          |             |             |
| **Lodestar** | **2000**       | **1,331.3 μs** |   **122.18 μs** |  **6.70 μs** |  **1.00** |    **0.01** |   **7.8125** |        **-** |   **131.74 KB** |        **1.00** |
| Accord   | 2000       | 7,392.5 μs | 1,019.15 μs | 55.86 μs |  5.55 |    0.04 | 734.3750 | 359.3750 | 12015.21 KB |       91.20 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.OlsBenchmarks-report-github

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

### Lodestar.Stats.Benchmarks.QuantileBenchmarks-report-github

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

| Method                       | Mean           | Error         | StdDev     | Ratio      | RatioSD   | Allocated | Alloc Ratio |
|----------------------------- |---------------:|--------------:|-----------:|-----------:|----------:|----------:|------------:|
| NormalQuantile               |      0.0416 ns |     0.1921 ns |  0.0105 ns |       1.05 |      0.33 |         - |          NA |
| NormalQuantileFarTail        |      0.0441 ns |     0.2280 ns |  0.0125 ns |       1.11 |      0.37 |         - |          NA |
| StudentQuantile              | 14,184.9290 ns | 1,436.1284 ns | 78.7190 ns | 356,738.00 | 79,773.70 |         - |          NA |
| StudentQuantileCauchyFarTail |  2,312.2612 ns |    69.7963 ns |  3.8258 ns |  58,151.26 | 13,000.92 |         - |          NA |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.RankTestBenchmarks-report-github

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

| Method                    | SampleSize | Ties  | Mean        | Error       | StdDev    | Gen0     | Gen1     | Gen2     | Allocated  |
|-------------------------- |----------- |------ |------------:|------------:|----------:|---------:|---------:|---------:|-----------:|
| **KruskalWallisTest**         | **10000**      | **False** |  **1,189.4 μs** |   **206.69 μs** |  **11.33 μs** |        **-** |        **-** |        **-** |       **82 B** |
| WilcoxonPaired            | 10000      | False |    308.6 μs |    10.12 μs |   0.55 μs |   2.9297 |        - |        - |    80057 B |
| KruskalWallisManyGroups   | 10000      | False |    534.5 μs |    56.44 μs |   3.09 μs |  83.0078 |  83.0078 |  83.0078 |   741656 B |
| WilcoxonPooledDifferences | 10000      | False |    935.9 μs |    71.59 μs |   3.92 μs |        - |        - |        - |          - |
| MannWhitneyTest           | 10000      | False |    494.0 μs |     6.67 μs |   0.37 μs |        - |        - |        - |          - |
| **KruskalWallisTest**         | **10000**      | **True**  |    **680.1 μs** |    **16.02 μs** |   **0.88 μs** |        **-** |        **-** |        **-** |       **81 B** |
| WilcoxonPaired            | 10000      | True  |    281.6 μs |    15.81 μs |   0.87 μs |   2.9297 |        - |        - |    80057 B |
| KruskalWallisManyGroups   | 10000      | True  |    511.3 μs |   266.21 μs |  14.59 μs |  83.0078 |  83.0078 |  83.0078 |   741656 B |
| WilcoxonPooledDifferences | 10000      | True  |    800.8 μs |     4.39 μs |   0.24 μs |        - |        - |        - |          - |
| MannWhitneyTest           | 10000      | True  |    436.7 μs |     4.21 μs |   0.23 μs |        - |        - |        - |          - |
| **KruskalWallisTest**         | **100000**     | **False** | **12,805.9 μs** |   **413.08 μs** |  **22.64 μs** |        **-** |        **-** |        **-** |          **-** |
| WilcoxonPaired            | 100000     | False |  3,568.7 μs |   257.11 μs |  14.09 μs | 113.2813 | 113.2813 | 113.2813 |   800172 B |
| KruskalWallisManyGroups   | 100000     | False |  4,807.1 μs | 2,671.02 μs | 146.41 μs | 656.2500 | 656.2500 | 656.2500 |  5062783 B |
| WilcoxonPooledDifferences | 100000     | False | 21,433.5 μs | 4,577.42 μs | 250.90 μs | 468.7500 | 468.7500 | 468.7500 | 19462711 B |
| MannWhitneyTest           | 100000     | False |  5,528.3 μs |   527.17 μs |  28.90 μs |        - |        - |        - |          - |
| **KruskalWallisTest**         | **100000**     | **True**  |  **7,011.0 μs** |   **638.01 μs** |  **34.97 μs** |        **-** |        **-** |        **-** |       **88 B** |
| WilcoxonPaired            | 100000     | True  |  3,063.7 μs |   289.31 μs |  15.86 μs | 113.2813 | 113.2813 | 113.2813 |   800172 B |
| KruskalWallisManyGroups   | 100000     | True  |  3,800.4 μs |   284.49 μs |  15.59 μs | 660.1563 | 660.1563 | 660.1563 |  5062782 B |
| WilcoxonPooledDifferences | 100000     | True  | 16,303.1 μs | 2,577.20 μs | 141.27 μs | 562.5000 | 562.5000 | 562.5000 | 19281722 B |
| MannWhitneyTest           | 100000     | True  |  4,454.6 μs |    95.55 μs |   5.24 μs |        - |        - |        - |          - |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.RobustCovarianceBenchmarks-report-github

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

### Lodestar.Stats.Benchmarks.StatsBenchmarks-report-github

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

| Method              | SampleSize | Mean            | Error         | StdDev       | Ratio   | RatioSD | Gen0     | Gen1     | Gen2     | Allocated | Alloc Ratio |
|-------------------- |----------- |----------------:|--------------:|-------------:|--------:|--------:|---------:|---------:|---------:|----------:|------------:|
| **LodestarWelchT**      | **100**        |      **6,051.1 ns** |     **206.76 ns** |     **11.33 ns** |    **1.00** |    **0.00** |        **-** |        **-** |        **-** |      **64 B** |        **1.00** |
| AccordWelchT        | 100        |     30,577.1 ns |   6,402.94 ns |    350.97 ns |    5.05 |    0.05 |        - |        - |        - |     392 B |        6.12 |
| LodestarMannWhitney | 100        |      2,354.0 ns |     360.17 ns |     19.74 ns |    0.39 |    0.00 |        - |        - |        - |         - |        0.00 |
| AccordMannWhitney   | 100        |     23,560.6 ns |   3,711.16 ns |    203.42 ns |    3.89 |    0.03 |   0.9155 |   0.0305 |        - |   23336 B |      364.62 |
| LodestarChiSquare   | 100        |        111.2 ns |      10.47 ns |      0.57 ns |    0.02 |    0.00 |   0.0067 |        - |        - |     168 B |        2.62 |
| AccordChiSquare     | 100        |        210.2 ns |       4.80 ns |      0.26 ns |    0.03 |    0.00 |   0.0067 |        - |        - |     168 B |        2.62 |
|                     |            |                 |               |              |         |         |          |          |          |           |             |
| **LodestarWelchT**      | **10000**      |     **66,193.9 ns** |     **825.78 ns** |     **45.26 ns** |   **1.000** |    **0.00** |        **-** |        **-** |        **-** |      **64 B** |        **1.00** |
| AccordWelchT        | 10000      |    132,744.7 ns |   1,039.81 ns |     57.00 ns |   2.005 |    0.00 |        - |        - |        - |     392 B |        6.12 |
| LodestarMannWhitney | 10000      |    488,557.2 ns |   4,451.91 ns |    244.02 ns |   7.381 |    0.01 |        - |        - |        - |         - |        0.00 |
| AccordMannWhitney   | 10000      | 12,571,045.0 ns | 380,070.07 ns | 20,832.92 ns | 189.912 |    0.29 | 234.3750 | 234.3750 | 234.3750 | 2241217 B |   35,019.02 |
| LodestarChiSquare   | 10000      |        111.3 ns |      11.18 ns |      0.61 ns |   0.002 |    0.00 |   0.0067 |        - |        - |     168 B |        2.62 |
| AccordChiSquare     | 10000      |        211.3 ns |      14.88 ns |      0.82 ns |   0.003 |    0.00 |   0.0067 |        - |        - |     168 B |        2.62 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Stats.Benchmarks.VarianceAndFitBenchmarks-report-github

_As of 2026-12-01, measured at commit `b0b214a25e3066486d1255474650ff982749ce19`._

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

### Lodestar.Stats.Benchmarks.VectorAutoregressionBenchmarks-report-github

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

_As of 2026-12-01, measured at commit `b0b214a25e3066486d1255474650ff982749ce19`._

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

_As of 2026-12-01, measured at commit `b0b214a25e3066486d1255474650ff982749ce19`._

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

_As of 2026-12-01, measured at commit `b0b214a25e3066486d1255474650ff982749ce19`._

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

_As of 2026-12-01, measured at commit `b0b214a25e3066486d1255474650ff982749ce19`._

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

_As of 2026-12-01, measured at commit `b0b214a25e3066486d1255474650ff982749ce19`._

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

_As of 2026-12-01, measured at commit `b0b214a25e3066486d1255474650ff982749ce19`._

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

_As of 2026-12-01, measured at commit `b0b214a25e3066486d1255474650ff982749ce19`._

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

_As of 2026-12-01, measured at commit `b0b214a25e3066486d1255474650ff982749ce19`._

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

_As of 2026-12-01, measured at commit `b0b214a25e3066486d1255474650ff982749ce19`._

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

_As of 2026-12-01, measured at commit `b0b214a25e3066486d1255474650ff982749ce19`._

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

_As of 2026-12-01, measured at commit `b0b214a25e3066486d1255474650ff982749ce19`._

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

_As of 2026-12-01, measured at commit `b0b214a25e3066486d1255474650ff982749ce19`._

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

_As of 2026-12-01, measured at commit `b0b214a25e3066486d1255474650ff982749ce19`._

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

_As of 2026-12-01, measured at commit `b0b214a25e3066486d1255474650ff982749ce19`._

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

_As of 2026-12-01, measured at commit `b0b214a25e3066486d1255474650ff982749ce19`._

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

_As of 2026-12-01, measured at commit `b0b214a25e3066486d1255474650ff982749ce19`._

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

_As of 2026-11-18, measured at commit `1a87da350fbdf0a6f569275fd6868c72f0bd8371`._

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
Intel Xeon Platinum 8370C CPU 2.80GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]     : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX-512F+CD+BW+DQ+VL+VBMI
  Job-WUJWRU : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX-512F+CD+BW+DQ+VL+VBMI
  ShortRun   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX-512F+CD+BW+DQ+VL+VBMI

LaunchCount=1
```

<!-- markdownlint-disable MD060 -->

| Method                          | Job        | InvocationCount | IterationCount | RunStrategy | UnrollFactor | WarmupCount | RowCount | Mean         | Error        | StdDev       | Ratio | RatioSD | Gen0     | Gen1     | Gen2     | Allocated  | Alloc Ratio |
|-------------------------------- |----------- |---------------- |--------------- |------------ |------------- |------------ |--------- |-------------:|-------------:|-------------:|------:|--------:|---------:|---------:|---------:|-----------:|------------:|
| **Lodestar_OneHot**                 | **Job-WUJWRU** | **1**               | **20**             | **Throughput**  | **1**            | **5**           | **1000**     |    **345.13 μs** |    **55.936 μs** |    **62.172 μs** |  **1.03** |    **0.25** |        **-** |        **-** |        **-** |   **166.8 KB** |        **1.00** |
| Lodestar_Ordinal                | Job-WUJWRU | 1               | 20             | Throughput  | 1            | 5           | 1000     |    263.12 μs |    19.087 μs |    19.601 μs |  0.79 |    0.14 |        - |        - |        - |   17.84 KB |        0.11 |
| Lodestar_Impute                 | Job-WUJWRU | 1               | 20             | Throughput  | 1            | 5           | 1000     |     74.63 μs |     6.632 μs |     7.096 μs |  0.22 |    0.04 |        - |        - |        - |   32.18 KB |        0.19 |
| MlNet_OneHotEncoding_Fit        | Job-WUJWRU | 1               | 20             | Throughput  | 1            | 5           | 1000     |    357.81 μs |    23.264 μs |    26.791 μs |  1.07 |    0.20 |        - |        - |        - |   34.19 KB |        0.20 |
| MlNet_OneHotEncoding_Read       | Job-WUJWRU | 1               | 20             | Throughput  | 1            | 5           | 1000     |  1,583.94 μs |    92.747 μs |   103.088 μs |  4.73 |    0.85 |        - |        - |        - |  289.64 KB |        1.74 |
| MlNet_ReplaceMissingValues_Read | Job-WUJWRU | 1               | 20             | Throughput  | 1            | 5           | 1000     |  1,186.03 μs |    71.637 μs |    79.624 μs |  3.54 |    0.64 |        - |        - |        - |  309.91 KB |        1.86 |
|                                 |            |                 |                |             |              |             |          |              |              |              |       |         |          |          |          |            |             |
| Lodestar_OneHot                 | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |    170.33 μs |    10.573 μs |     0.580 μs |  1.00 |    0.00 |  49.8047 |  49.8047 |  49.8047 |  165.86 KB |        1.00 |
| Lodestar_Ordinal                | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |     85.92 μs |     5.619 μs |     0.308 μs |  0.50 |    0.00 |   0.6104 |        - |        - |   16.91 KB |        0.10 |
| Lodestar_Impute                 | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |     16.43 μs |     2.299 μs |     0.126 μs |  0.10 |    0.00 |   1.2512 |        - |        - |   31.42 KB |        0.19 |
| MlNet_OneHotEncoding_Fit        | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |  1,137.44 μs | 3,317.032 μs |   181.818 μs |  6.68 |    0.92 |  40.0391 |   6.8359 |        - |  986.36 KB |        5.95 |
| MlNet_OneHotEncoding_Read       | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |  1,014.02 μs | 1,308.978 μs |    71.749 μs |  5.95 |    0.37 |  31.2500 |   5.8594 |        - |   792.4 KB |        4.78 |
| MlNet_ReplaceMissingValues_Read | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |    246.79 μs |    63.458 μs |     3.478 μs |  1.45 |    0.02 |  12.2070 |  11.7188 |        - |  291.22 KB |        1.76 |
|                                 |            |                 |                |             |              |             |          |              |              |              |       |         |          |          |          |            |             |
| **Lodestar_OneHot**                 | **Job-WUJWRU** | **1**               | **20**             | **Throughput**  | **1**            | **5**           | **20000**    |  **5,620.41 μs** |   **322.909 μs** |   **302.049 μs** |  **1.00** |    **0.08** |        **-** |        **-** |        **-** | **3283.98 KB** |        **1.00** |
| Lodestar_Ordinal                | Job-WUJWRU | 1               | 20             | Throughput  | 1            | 5           | 20000    |  4,766.77 μs |   144.852 μs |   142.264 μs |  0.85 |    0.06 |        - |        - |        - |  314.71 KB |        0.10 |
| Lodestar_Impute                 | Job-WUJWRU | 1               | 20             | Throughput  | 1            | 5           | 20000    |    600.50 μs |    14.254 μs |    16.415 μs |  0.11 |    0.01 |        - |        - |        - |  625.65 KB |        0.19 |
| MlNet_OneHotEncoding_Fit        | Job-WUJWRU | 1               | 20             | Throughput  | 1            | 5           | 20000    |  3,579.04 μs |    25.307 μs |    29.143 μs |  0.64 |    0.04 |        - |        - |        - |   34.19 KB |        0.01 |
| MlNet_OneHotEncoding_Read       | Job-WUJWRU | 1               | 20             | Throughput  | 1            | 5           | 20000    | 12,922.72 μs | 3,241.637 μs | 3,733.074 μs |  2.31 |    0.67 |        - |        - |        - |  496.45 KB |        0.15 |
| MlNet_ReplaceMissingValues_Read | Job-WUJWRU | 1               | 20             | Throughput  | 1            | 5           | 20000    |  9,325.13 μs | 3,834.239 μs | 4,261.746 μs |  1.66 |    0.75 |        - |        - |        - |  445.48 KB |        0.14 |
|                                 |            |                 |                |             |              |             |          |              |              |              |       |         |          |          |          |            |             |
| Lodestar_OneHot                 | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |  4,223.81 μs |   522.981 μs |    28.666 μs |  1.00 |    0.01 | 984.3750 | 984.3750 | 984.3750 | 3291.54 KB |        1.00 |
| Lodestar_Ordinal                | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |  3,703.20 μs |   200.414 μs |    10.985 μs |  0.88 |    0.01 |  89.8438 |  89.8438 |  89.8438 |  314.42 KB |        0.10 |
| Lodestar_Impute                 | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |    395.99 μs |   107.622 μs |     5.899 μs |  0.09 |    0.00 | 115.2344 | 115.2344 | 115.2344 |  626.12 KB |        0.19 |
| MlNet_OneHotEncoding_Fit        | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |  1,590.77 μs | 1,412.537 μs |    77.426 μs |  0.38 |    0.02 |  19.5313 |   3.9063 |        - |  510.02 KB |        0.15 |
| MlNet_OneHotEncoding_Read       | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |  4,211.39 μs |   961.341 μs |    52.694 μs |  1.00 |    0.01 |  23.4375 |        - |        - |  568.95 KB |        0.17 |
| MlNet_ReplaceMissingValues_Read | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |  2,426.21 μs | 1,579.508 μs |    86.578 μs |  0.57 |    0.02 |  19.5313 |   7.8125 |        - |  472.64 KB |        0.14 |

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

_As of 2026-12-01, measured at commit `b0b214a25e3066486d1255474650ff982749ce19`._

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

_As of 2026-12-01, measured at commit `b0b214a25e3066486d1255474650ff982749ce19`._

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

_As of 2026-12-01, measured at commit `b0b214a25e3066486d1255474650ff982749ce19`._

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

_As of 2026-12-01, measured at commit `b0b214a25e3066486d1255474650ff982749ce19`._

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

_As of 2026-12-01, measured at commit `b0b214a25e3066486d1255474650ff982749ce19`._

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

_As of 2026-12-01, measured at commit `b0b214a25e3066486d1255474650ff982749ce19`._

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

_As of 2026-12-01, measured at commit `b0b214a25e3066486d1255474650ff982749ce19`._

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

_As of 2026-12-01, measured at commit `b0b214a25e3066486d1255474650ff982749ce19`._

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

_As of 2026-12-01, measured at commit `b0b214a25e3066486d1255474650ff982749ce19`._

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

_As of 2026-12-01, measured at commit `b0b214a25e3066486d1255474650ff982749ce19`._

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

_As of 2026-12-01, measured at commit `b0b214a25e3066486d1255474650ff982749ce19`._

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

_As of 2026-12-01, measured at commit `b0b214a25e3066486d1255474650ff982749ce19`._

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

_As of 2026-12-01, measured at commit `b0b214a25e3066486d1255474650ff982749ce19`._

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

_As of 2026-12-01, measured at commit `b0b214a25e3066486d1255474650ff982749ce19`._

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

_As of 2026-12-01, measured at commit `b0b214a25e3066486d1255474650ff982749ce19`._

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

_As of 2026-12-01, measured at commit `b0b214a25e3066486d1255474650ff982749ce19`._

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

_As of 2026-12-01, measured at commit `b0b214a25e3066486d1255474650ff982749ce19`._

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

_As of 2026-12-01, measured at commit `b0b214a25e3066486d1255474650ff982749ce19`._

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

_As of 2026-12-01, measured at commit `b0b214a25e3066486d1255474650ff982749ce19`._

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

_As of 2026-12-01, measured at commit `b0b214a25e3066486d1255474650ff982749ce19`._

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

_As of 2026-12-01, measured at commit `b0b214a25e3066486d1255474650ff982749ce19`._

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

_As of 2026-12-01, measured at commit `b0b214a25e3066486d1255474650ff982749ce19`._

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

_As of 2026-11-18, measured at commit `1a87da350fbdf0a6f569275fd6868c72f0bd8371`._

```text
BenchmarkDotNet v0.14.0, Ubuntu 26.04.1 LTS (Resolute Raccoon)
Intel Xeon Platinum 8370C CPU 2.80GHz, 1 CPU, 4 logical and 2 physical cores
.NET SDK 11.0.100
  [Host]     : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX-512F+CD+BW+DQ+VL+VBMI
  Job-YEIKII : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX-512F+CD+BW+DQ+VL+VBMI
  ShortRun   : .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX-512F+CD+BW+DQ+VL+VBMI

LaunchCount=1
```

<!-- markdownlint-disable MD060 -->

| Method                            | Job        | InvocationCount | IterationCount | RunStrategy | UnrollFactor | WarmupCount | RowCount | Mean          | Error         | StdDev        | Ratio | RatioSD | Gen0     | Gen1     | Gen2     | Allocated | Alloc Ratio |
|---------------------------------- |----------- |---------------- |--------------- |------------ |------------- |------------ |--------- |--------------:|--------------:|--------------:|------:|--------:|---------:|---------:|---------:|----------:|------------:|
| **Lodestar_MinMax**                   | **Job-YEIKII** | **1**               | **20**             | **Throughput**  | **1**            | **5**           | **1000**     |     **99.045 μs** |     **4.1561 μs** |     **4.4470 μs** |  **1.00** |    **0.06** |        **-** |        **-** |        **-** |   **81632 B** |        **1.00** |
| Lodestar_MaxAbs                   | Job-YEIKII | 1               | 20             | Throughput  | 1            | 5           | 1000     |     94.099 μs |     7.0902 μs |     7.8807 μs |  0.95 |    0.09 |        - |        - |        - |   81096 B |        0.99 |
| Lodestar_Robust                   | Job-YEIKII | 1               | 20             | Throughput  | 1            | 5           | 1000     |  2,045.478 μs |    31.0013 μs |    35.7012 μs | 20.69 |    0.92 |        - |        - |        - |  161352 B |        1.98 |
| Lodestar_Standard                 | Job-YEIKII | 1               | 20             | Throughput  | 1            | 5           | 1000     |    102.181 μs |     6.7362 μs |     7.4873 μs |  1.03 |    0.09 |        - |        - |        - |   81560 B |        1.00 |
| Lodestar_Standard_SparseFit       | Job-YEIKII | 1               | 20             | Throughput  | 1            | 5           | 1000     |     70.576 μs |    11.2517 μs |    12.0392 μs |  0.71 |    0.12 |        - |        - |        - |         - |        0.00 |
| Lodestar_MaxAbs_SparseFit         | Job-YEIKII | 1               | 20             | Throughput  | 1            | 5           | 1000     |     62.455 μs |     1.8690 μs |     1.8356 μs |  0.63 |    0.03 |        - |        - |        - |         - |        0.00 |
| Lodestar_MaxAbs_SparseClip        | Job-YEIKII | 1               | 20             | Throughput  | 1            | 5           | 1000     |     91.043 μs |     7.1932 μs |     7.0647 μs |  0.92 |    0.08 |        - |        - |        - |   27856 B |        0.34 |
| MlNet_NormalizeMinMax_Fit         | Job-YEIKII | 1               | 20             | Throughput  | 1            | 5           | 1000     |    352.243 μs |    15.1314 μs |    17.4253 μs |  3.56 |    0.23 |        - |        - |        - |    9528 B |        0.12 |
| MlNet_NormalizeMinMax_Read        | Job-YEIKII | 1               | 20             | Throughput  | 1            | 5           | 1000     |  2,242.920 μs |   139.1484 μs |   154.6631 μs | 22.69 |    1.79 |        - |        - |        - |  331160 B |        4.06 |
| MlNet_NormalizeRobustScaling_Read | Job-YEIKII | 1               | 20             | Throughput  | 1            | 5           | 1000     |  5,444.374 μs |    90.4801 μs |   100.5684 μs | 55.07 |    2.46 |        - |        - |        - |  461776 B |        5.66 |
|                                   |            |                 |                |             |              |             |          |               |               |               |       |         |          |          |          |           |             |
| Lodestar_MinMax                   | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |     47.087 μs |    10.1848 μs |     0.5583 μs |  1.00 |    0.01 |   3.1738 |        - |        - |   80896 B |       1.000 |
| Lodestar_MaxAbs                   | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |     40.940 μs |     7.9238 μs |     0.4343 μs |  0.87 |    0.01 |   3.1738 |        - |        - |   80336 B |       0.993 |
| Lodestar_Robust                   | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |    451.769 μs |    17.2377 μs |     0.9449 μs |  9.60 |    0.10 |   6.3477 |        - |        - |  160616 B |       1.985 |
| Lodestar_Standard                 | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |     55.609 μs |     0.8095 μs |     0.0444 μs |  1.18 |    0.01 |   3.1738 |        - |        - |   80824 B |       0.999 |
| Lodestar_Standard_SparseFit       | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |      9.808 μs |     0.3594 μs |     0.0197 μs |  0.21 |    0.00 |   0.0305 |        - |        - |     824 B |       0.010 |
| Lodestar_MaxAbs_SparseFit         | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |      6.926 μs |     0.8193 μs |     0.0449 μs |  0.15 |    0.00 |   0.0076 |        - |        - |     376 B |       0.005 |
| Lodestar_MaxAbs_SparseClip        | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |     11.975 μs |     1.4421 μs |     0.0790 μs |  0.25 |    0.00 |   1.0681 |   0.0153 |        - |   27120 B |       0.335 |
| MlNet_NormalizeMinMax_Fit         | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |  1,856.174 μs | 5,034.6519 μs |   275.9663 μs | 39.42 |    5.09 |  55.6641 |   7.3242 |        - | 1398987 B |      17.294 |
| MlNet_NormalizeMinMax_Read        | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |  1,150.716 μs |   505.7121 μs |    27.7198 μs | 24.44 |    0.57 |  25.3906 |        - |        - |  655969 B |       8.109 |
| MlNet_NormalizeRobustScaling_Read | ShortRun   | Default         | 3              | Default     | 16           | 3           | 1000     |  1,737.889 μs | 3,038.8128 μs |   166.5676 μs | 36.91 |    3.09 |  23.4375 |        - |        - |  623401 B |       7.706 |
|                                   |            |                 |                |             |              |             |          |               |               |               |       |         |          |          |          |           |             |
| **Lodestar_MinMax**                   | **Job-YEIKII** | **1**               | **20**             | **Throughput**  | **1**            | **5**           | **20000**    |  **1,364.599 μs** |    **13.4171 μs** |    **14.3561 μs** |  **1.00** |    **0.01** |        **-** |        **-** |        **-** | **1601632 B** |       **1.000** |
| Lodestar_MaxAbs                   | Job-YEIKII | 1               | 20             | Throughput  | 1            | 5           | 20000    |  1,251.493 μs |    12.4791 μs |    13.3525 μs |  0.92 |    0.01 |        - |        - |        - | 1601096 B |       1.000 |
| Lodestar_Robust                   | Job-YEIKII | 1               | 20             | Throughput  | 1            | 5           | 20000    | 14,338.034 μs |    61.0404 μs |    65.3125 μs | 10.51 |    0.12 |        - |        - |        - | 3201352 B |       1.999 |
| Lodestar_Standard                 | Job-YEIKII | 1               | 20             | Throughput  | 1            | 5           | 20000    |  1,486.996 μs |    18.6393 μs |    21.4650 μs |  1.09 |    0.02 |        - |        - |        - | 1601272 B |       1.000 |
| Lodestar_Standard_SparseFit       | Job-YEIKII | 1               | 20             | Throughput  | 1            | 5           | 20000    |    448.651 μs |    11.8778 μs |    13.2021 μs |  0.33 |    0.01 |        - |        - |        - |         - |       0.000 |
| Lodestar_MaxAbs_SparseFit         | Job-YEIKII | 1               | 20             | Throughput  | 1            | 5           | 20000    |    398.089 μs |    16.7585 μs |    19.2992 μs |  0.29 |    0.01 |        - |        - |        - |         - |       0.000 |
| Lodestar_MaxAbs_SparseClip        | Job-YEIKII | 1               | 20             | Throughput  | 1            | 5           | 20000    |    489.546 μs |    17.9825 μs |    19.2410 μs |  0.36 |    0.01 |        - |        - |        - |  559752 B |       0.349 |
| MlNet_NormalizeMinMax_Fit         | Job-YEIKII | 1               | 20             | Throughput  | 1            | 5           | 20000    |  5,376.579 μs |   424.4134 μs |   488.7551 μs |  3.94 |    0.35 |        - |        - |        - |    9528 B |       0.006 |
| MlNet_NormalizeMinMax_Read        | Job-YEIKII | 1               | 20             | Throughput  | 1            | 5           | 20000    | 22,105.078 μs | 3,375.4475 μs | 3,887.1703 μs | 16.20 |    2.79 |        - |        - |        - |  435712 B |       0.272 |
| MlNet_NormalizeRobustScaling_Read | Job-YEIKII | 1               | 20             | Throughput  | 1            | 5           | 20000    | 19,263.635 μs |   323.0295 μs |   359.0464 μs | 14.12 |    0.29 |        - |        - |        - | 4277384 B |       2.671 |
|                                   |            |                 |                |             |              |             |          |               |               |               |       |         |          |          |          |           |             |
| Lodestar_MinMax                   | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |  1,186.825 μs |   572.3945 μs |    31.3749 μs |  1.00 |    0.03 | 330.0781 | 330.0781 | 330.0781 | 1601382 B |       1.000 |
| Lodestar_MaxAbs                   | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |  1,083.402 μs | 1,012.2115 μs |    55.4827 μs |  0.91 |    0.05 | 330.0781 | 330.0781 | 330.0781 | 1600551 B |       0.999 |
| Lodestar_Robust                   | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    | 13,779.375 μs | 1,079.3633 μs |    59.1635 μs | 11.62 |    0.27 | 875.0000 | 875.0000 | 875.0000 | 3201194 B |       1.999 |
| Lodestar_Standard                 | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |  1,449.311 μs | 1,714.8171 μs |    93.9949 μs |  1.22 |    0.07 | 330.0781 | 330.0781 | 330.0781 | 1601054 B |       1.000 |
| Lodestar_Standard_SparseFit       | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |    340.474 μs |    53.6593 μs |     2.9412 μs |  0.29 |    0.01 |        - |        - |        - |     824 B |       0.001 |
| Lodestar_MaxAbs_SparseFit         | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |    283.694 μs |    56.4080 μs |     3.0919 μs |  0.24 |    0.01 |        - |        - |        - |     376 B |       0.000 |
| Lodestar_MaxAbs_SparseClip        | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |    428.826 μs |   268.7840 μs |    14.7330 μs |  0.36 |    0.01 | 126.9531 | 124.0234 | 124.0234 |  560100 B |       0.350 |
| MlNet_NormalizeMinMax_Fit         | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |  1,373.617 μs |   811.7776 μs |    44.4963 μs |  1.16 |    0.04 |  13.6719 |   3.9063 |        - |  354153 B |       0.221 |
| MlNet_NormalizeMinMax_Read        | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    |  4,605.213 μs | 1,793.4379 μs |    98.3044 μs |  3.88 |    0.11 |  23.4375 |        - |        - |  591640 B |       0.369 |
| MlNet_NormalizeRobustScaling_Read | ShortRun   | Default         | 3              | Default     | 16           | 3           | 20000    | 18,690.535 μs |   867.0907 μs |    47.5282 μs | 15.76 |    0.36 | 156.2500 |  62.5000 |        - | 4298542 B |       2.684 |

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

_As of 2026-12-01, measured at commit `b0b214a25e3066486d1255474650ff982749ce19`._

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

### Lodestar.Text.Benchmarks.SplitterIncumbentBenchmarks-report-github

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

| Method                          | SampleCount | Mean          | Error      | StdDev     | Ratio | RatioSD | Gen0     | Gen1     | Gen2     | Allocated  | Alloc Ratio |
|-------------------------------- |------------ |--------------:|-----------:|-----------:|------:|--------:|---------:|---------:|---------:|-----------:|------------:|
| **Lodestar_KFold**                  | **10000**       |     **96.128 μs** |   **4.780 μs** |  **0.2620 μs** |  **1.00** |    **0.00** |  **11.1084** |   **4.6387** |        **-** |  **274.17 KB** |        **1.00** |
| Lodestar_StratifiedKFold        | 10000       |    177.315 μs |  23.551 μs |  1.2909 μs |  1.84 |    0.01 |  12.6953 |   4.3945 |        - |  313.77 KB |        1.14 |
| Lodestar_TrainTest              | 10000       |      5.644 μs |   3.409 μs |  0.1869 μs |  0.06 |    0.00 |   1.5945 |   0.1755 |        - |   39.19 KB |        0.14 |
| MlNet_CrossValidationSplit      | 10000       |    389.083 μs | 222.888 μs | 12.2173 μs |  4.05 |    0.11 |        - |        - |        - |   40.55 KB |        0.15 |
| MlNet_CrossValidationSplit_Read | 10000       |  5,598.473 μs | 192.379 μs | 10.5450 μs | 58.24 |    0.17 |        - |        - |        - |  148.65 KB |        0.54 |
| MlNet_TrainTestSplit            | 10000       |     89.368 μs |  25.125 μs |  1.3772 μs |  0.93 |    0.01 |   0.4883 |        - |        - |   12.55 KB |        0.05 |
| MlNet_TrainTestSplit_Read       | 10000       |  1,050.963 μs |  48.554 μs |  2.6614 μs | 10.93 |    0.04 |        - |        - |        - |   34.17 KB |        0.12 |
|                                 |             |               |            |            |       |         |          |          |          |            |             |
| **Lodestar_KFold**                  | **100000**      |  **1,312.387 μs** | **737.690 μs** | **40.4353 μs** |  **1.00** |    **0.04** | **439.4531** | **429.6875** | **423.8281** | **2738.36 KB** |       **1.000** |
| Lodestar_StratifiedKFold        | 100000      |  2,037.914 μs |  63.652 μs |  3.4890 μs |  1.55 |    0.04 | 519.5313 | 507.8125 | 503.9063 | 3130.31 KB |       1.143 |
| Lodestar_TrainTest              | 100000      |     92.383 μs |  26.134 μs |  1.4325 μs |  0.07 |    0.00 |  47.4854 |  47.4854 |  47.4854 |   391.1 KB |       0.143 |
| MlNet_CrossValidationSplit      | 100000      |    454.771 μs |  75.973 μs |  4.1643 μs |  0.35 |    0.01 |   1.4648 |   0.4883 |        - |   40.55 KB |       0.015 |
| MlNet_CrossValidationSplit_Read | 100000      | 41,167.258 μs | 323.221 μs | 17.7168 μs | 31.39 |    0.85 |        - |        - |        - |  148.78 KB |       0.054 |
| MlNet_TrainTestSplit            | 100000      |     90.572 μs |  12.386 μs |  0.6789 μs |  0.07 |    0.00 |   0.4883 |   0.1221 |        - |   12.55 KB |       0.005 |
| MlNet_TrainTestSplit_Read       | 100000      |  7,293.571 μs | 534.326 μs | 29.2882 μs |  5.56 |    0.15 |        - |        - |        - |   34.17 KB |       0.012 |

<!-- markdownlint-enable MD060 -->

### Lodestar.Text.Benchmarks.StopWordBenchmarks-report-github

_As of 2026-12-01, measured at commit `b0b214a25e3066486d1255474650ff982749ce19`._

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

### Lodestar.Text.Benchmarks.TextRankBenchmarks-report-github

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

| Method  | Words | Mean        | Error       | StdDev    | Gen0     | Gen1     | Gen2     | Allocated  |
|-------- |------ |------------:|------------:|----------:|---------:|---------:|---------:|-----------:|
| **Extract** | **2000**  |    **645.2 μs** |    **57.03 μs** |   **3.13 μs** |  **30.2734** |  **10.7422** |        **-** |  **499.33 KB** |
| **Extract** | **8000**  |  **2,810.9 μs** |   **294.36 μs** |  **16.14 μs** | **121.0938** |  **78.1250** |  **39.0625** | **1965.54 KB** |
| **Extract** | **32000** | **11,644.1 μs** | **1,843.01 μs** | **101.02 μs** | **859.3750** | **859.3750** | **734.3750** | **7946.75 KB** |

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

_As of 2026-12-01, measured at commit `b0b214a25e3066486d1255474650ff982749ce19`._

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

_As of 2026-12-02, measured at commit `ee55277ce346b53065b27c3a55c6aca503d06dd9`._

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

_As of 2026-12-01, measured at commit `b0b214a25e3066486d1255474650ff982749ce19`._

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

### compare-cdist

_As of 2026-12-01, measured at commit `b0b214a25e3066486d1255474650ff982749ce19`._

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

_As of 2026-12-03, measured at commit `795653b2c9ba3880d7919d7a659f77ca59d39980`._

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

_As of 2026-12-01, measured at commit `b0b214a25e3066486d1255474650ff982749ce19`._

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

_As of 2026-12-01, measured at commit `b0b214a25e3066486d1255474650ff982749ce19`._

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

_As of 2026-12-01, measured at commit `b0b214a25e3066486d1255474650ff982749ce19`._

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

_As of 2026-12-01, measured at commit `b0b214a25e3066486d1255474650ff982749ce19`._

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

_As of 2026-12-01, measured at commit `b0b214a25e3066486d1255474650ff982749ce19`._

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

_As of 2026-12-03, measured at commit `795653b2c9ba3880d7919d7a659f77ca59d39980`._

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

_As of 2026-12-03, measured at commit `795653b2c9ba3880d7919d7a659f77ca59d39980`._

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

### compare-transformers

_As of 2026-12-02, measured at commit `ee55277ce346b53065b27c3a55c6aca503d06dd9`._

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
