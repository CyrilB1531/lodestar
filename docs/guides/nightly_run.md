# Nightly benchmark run

<!-- nightly-baseline: abe1229cdef482e03997ddd0d364e6a51afe2dd4 -->
<!-- nightly-owed: TiledCosineTopKBenchmarks TiledMinHashSignaturesBenchmarks TiledSparseDenseProductBenchmarks -->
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

- Commit: `abe1229cdef482e03997ddd0d364e6a51afe2dd4`
- Previous run: `abe1229cdef482e03997ddd0d364e6a51afe2dd4`
- Runner: Linux / X64 (GitHub hosted)

## Classes re-run

Selected by `tools/select_benchmarks.py` from the sources that changed since the previous run, and what earlier nights owed:

- `CosineTopKSelectionBenchmarks`

### Lodestar.Gpu.Benchmarks.CosineTopKSelectionBenchmarks-report-github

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

## Asked for last

Each was cut at its phase's stop, tonight or on an earlier night and not run since, or left unsettled by a step that died. They are asked for after everything else, so one that does not fit the window takes only what the rest leave.

- `TiledCosineTopKBenchmarks`
- `TiledMinHashSignaturesBenchmarks`
- `TiledSparseDenseProductBenchmarks`

## Ratios that moved

Read against `bench/nightly/ratios.csv` by `tools/nightly_series.py`, under the thresholds that script sets. A ratio moves when either side of it does: read its baseline before calling a movement a regression.

**New tonight: 3.** Each of these had not moved on its previous reading.

| class | parameters | method | kind | tonight | against | change | threshold |
| --- | --- | --- | --- | ---: | ---: | ---: | ---: |
| `CosineTopKSelectionBenchmarks` | Documents=10000, K=100, Device=CPUAc(...) GPU) [26] | `GpuResident` | step | 5359.11 | 2785.47 | +92% | 30% |
| `CosineTopKSelectionBenchmarks` | Documents=10000, K=1000, Device=CPUAc(...) GPU) [26] | `GpuResident` | step | 3579.39 | 2243.45 | +60% | 30% |
| `CosineTopKSelectionBenchmarks` | Documents=10000, K=10, Device=CPUAc(...) GPU) [26] | `GpuResident` | step | 4330.72 | 2776.82 | +56% | 30% |

**Still away from their median: 3.** These moved on an earlier run, and their median has not caught up yet.

| class | parameters | method | kind | tonight | against | change | threshold |
| --- | --- | --- | --- | ---: | ---: | ---: | ---: |
| `CosineTopKSelectionBenchmarks` | Documents=100000, K=10, Device=CPUAc(...) GPU) [26] | `GpuResident` | step | 4066.91 | 1942.36 | +109% | 30% |
| `CosineTopKSelectionBenchmarks` | Documents=100000, K=100, Device=CPUAc(...) GPU) [26] | `GpuResident` | step | 3974.91 | 1918.62 | +107% | 30% |
| `CosineTopKSelectionBenchmarks` | Documents=100000, K=1000, Device=CPUAc(...) GPU) [26] | `GpuResident` | step | 3787.32 | 1871.93 | +102% | 30% |
