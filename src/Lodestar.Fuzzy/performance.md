# Performance — Lodestar.Fuzzy

What `Lodestar.Fuzzy` costs against the library a reader would otherwise reach for. How to read
a row, and what this page leaves out:
[`docs/guides/performance.md`](../../docs/guides/performance.md#how-to-read-a-row).

## [`Levenshtein.Distance`](../../docs/reference/text/distances/levenshtein-distance.md) against Fastenshtein 1.0.12, Quickenshtein 1.5.1 and F23.StringSimilarity 7.0.1

Machine: AMD Ryzen 7 8700G w/ Radeon 780M Graphics, 1 CPU, 16 logical and 8 physical cores
(BenchmarkDotNet's own header), Ubuntu 26.04.1 LTS, .NET SDK 10.0.401, .NET 10.0.12 runtime,
AVX-512. Window: `BenchmarkDotNet` 0.14.0, **default job**, 2026-09-14, one run per class. The
class and its agreement check:
[`bench/README.md`](https://github.com/CyrilB1531/lodestar/blob/main/bench/README.md#15-against-the-net-incumbents-issue-438)
section 15.

| Length | Lodestar | Fastenshtein | Quickenshtein | F23.StringSimilarity |
| ---: | ---: | ---: | ---: | ---: |
| 8 | **15.71 ns**, 0 B | 46.11 ns, 56 B | 48.27 ns, 0 B | 103.42 ns, 128 B |
| 64 | **178.57 ns**, 0 B | 3,339.85 ns, 280 B | 727.63 ns, 0 B | 5,443.03 ns, 576 B |
| 512 | **7,097.59 ns**, 0 B | 239,725.19 ns, 2,072 B | 19,810.70 ns, 0 B | 452,681.32 ns, 4,160 B |

**Ahead of all three at every length**: 2.8× to 4.1× against Quickenshtein, the closest, and 2.9× to
63.8× against the other two. Neither Lodestar nor Quickenshtein allocates.

## `Fuzz` against Raffinert.FuzzySharp 7.0.0

Machine: AMD Ryzen 7 8700G w/ Radeon 780M Graphics, 1 CPU, 16 logical and 8 physical cores
(BenchmarkDotNet's own header), Ubuntu 26.04.1 LTS, .NET SDK 10.0.405, .NET 10.0.16 runtime,
AVX-512. Window: `BenchmarkDotNet` 0.15.8, **default job**, in-process, 2026-12-09, one run per
class, with another process holding about two of the sixteen threads throughout. The class and its
agreement check:
[`bench/README.md`](https://github.com/CyrilB1531/lodestar/blob/main/bench/README.md#15-against-the-net-incumbents-issue-438)
section 15.

| Operation | Lodestar | FuzzySharp | Faster |
| --- | ---: | ---: | ---: |
| [`Fuzz.Ratio`](../../docs/reference/fuzzy/matching/fuzz-ratio.md) | 69.57 ns, 0 B | **60.71 ns**, 0 B | FuzzySharp, 1.15× |
| [`Fuzz.PartialRatio`](../../docs/reference/fuzzy/matching/fuzz-partialratio.md) | **345.87 ns**, 0 B | 356.45 ns, 0 B | Lodestar, 1.03× |
| [`Fuzz.TokenSetRatio`](../../docs/reference/fuzzy/matching/fuzz-tokensetratio.md) | **262.94 ns**, 0 B | 283.50 ns, 0 B | Lodestar, 1.08× |
| [`Fuzz.WRatio`](../../docs/reference/fuzzy/matching/fuzz-wratio.md) | **457.54 ns**, 0 B | 586.01 ns, 0 B | Lodestar, 1.28× |

**Ahead on three of four, and neither side allocates on this pair**, whose lengths keep `WRatio`
off its partial branch; that branch joins the tokens into strings.
[`Fuzz.Ratio`](../../docs/reference/fuzzy/matching/fuzz-ratio.md) is 9 ns behind, and that time is
in `Lodestar.Text`'s `Indel`. The harness builds against the `Lodestar.Text` source, so every row
here runs the kernels this package reaches at that package's next release. The
`TokenSetRatio` and `WRatio` rows carry a standard deviation of 58 and 76 ns from the shared
machine; the medians, 232 against 264 ns and 458 against 585 ns, say the same.

## The score matrix against FuzzySharp and `rapidfuzz` (issues #1123, #1904)

Full method and what each row does and does not compare:
[`bench/README.md`](https://github.com/CyrilB1531/lodestar/blob/main/bench/README.md#56-the-score-matrix-against-fuzzysharp-and-rapidfuzz-issue-1123).
Machine: the AMD Ryzen 7 8700G named above. Window: `BenchmarkDotNet` 0.15.8, default job,
in-process, 2026-12-09, under the same load. Phrases of three words and an index, so no pair scores
100 by accident.

| size | Lodestar | FuzzySharp 7.0.0 `Process.Cdist` | FuzzySharp / Lodestar | the loop by hand |
| ---: | ---: | ---: | ---: | ---: |
| 50 × 50 | **13.25 μs**, 85.67 KB | 34.89 μs, 81.23 KB | **2.63** | 87.55 μs |
| 200 × 200 | **248.44 μs**, 383.26 KB | 598.79 μs, 532.54 KB | **2.41** | 2,093.13 μs |
| 500 × 500 | **1,425.92 μs**, 2,033.07 KB | 3,690.24 μs, 2,497.88 KB | **2.59** | 12,647.67 μs |

**Both calls build a query's table once.** The last column is the same double loop written
against [`Fuzz.Ratio`](../../docs/reference/fuzzy/matching/fuzz-ratio.md): `Process.Cdist` is 6.6×
to 8.9× faster than what a caller could write. A query of 1 to 64 Latin-1 units takes one lane of
a SIMD register beside others of its width, so one pass over a choice scores every query of the
batch, where enough queries share its width to pay for the tables; a longer one holds an
[`IndelPattern`](../../docs/reference/text/distances/indelpattern.md), which keeps its table up to
128 Latin-1 units.

Against `rapidfuzz` 3.14.6 through `compare-cdist`, one run of each side, milliseconds per
operation, best of five, `dtype=np.float64` and `workers=1` on the Python side so both compute the
same thing:

| n a side | scorer | Lodestar | `rapidfuzz` | ratio |
| ---: | --- | ---: | ---: | ---: |
| 50 | `Ratio` | **0.010 ms** | 0.018 ms | **1.78** |
| 50 | `WRatio` | **0.751 ms** | 1.166 ms | **1.55** |
| 200 | `Ratio` | **0.201 ms** | 0.220 ms | **1.10** |
| 200 | `WRatio` | **11.685 ms** | 18.013 ms | **1.54** |
| 500 | `Ratio` | **1.180 ms** | 1.316 ms | **1.12** |
| 500 | `WRatio` | **68.373 ms** | 108.817 ms | **1.59** |

**Ahead on both scorers at every size.** `WRatio` holds the
query's tokens across a row and skips a pair once a bound on what remains cannot reach the cutoff,
which a matrix with no cutoff never asks for; the 1.5× there is the scorer itself.

**At 200 a side the matrix's own allocation is half the time.** A 200 × 200 matrix of `double` is
320 KB, past the large-object threshold, and once the collector starts handing back freshly
committed pages each call faults its pages in on the first write: the kernel itself measures
0.085 ms with `DOTNET_GCLOHThreshold` raised past the array, and 0.18 to 0.19 ms without. Read the
200 rows as an allocation and a scan.

**A cold probe nearly went into this document.** One unwarmed `Stopwatch` pass over 200 × 200 read
25.5 ms against the reference's 0.5 — 51×, all of it JIT. Warm every side before believing a factor.

## The score matrix under a cutoff, against `rapidfuzz` (issues #1134, #1904)

Full method, the corpus rule and what the cutoff does to each side:
[`bench/README.md`](https://github.com/CyrilB1531/lodestar/blob/main/bench/README.md#58-the-cutoff-that-skips-a-pair-rather-than-reporting-it-issue-1134).
Machine: the AMD Ryzen 7 8700G named above. Window: `compare-cdist`, 2026-12-09, best of five,
under the same load. Phrases of one to six words and an index, which is what gives a length bound
anything to reject.

| n a side | cutoff | Lodestar | `rapidfuzz` 3.14.6 | ratio |
| ---: | ---: | ---: | ---: | ---: |
| 50 | none | **0.010 ms** | 0.015 ms | **1.52** |
| 50 | 90 | **0.010 ms** | 0.015 ms | **1.54** |
| 200 | none | 0.190 ms | **0.178 ms** | 0.93 |
| 200 | 90 | 0.191 ms | **0.178 ms** | 0.93 |
| 500 | none | **0.623 ms** | 1.039 ms | **1.67** |
| 500 | 90 | **0.623 ms** | 1.041 ms | **1.67** |

**A cutoff buys neither side anything on a query a lane holds**, because the packed scan
scores a whole batch of queries against a choice at once and a bound on one pair cannot skip it.
The length bound still rejects a pair for a query not packed into a SIMD lane, and for `WRatio`. The
200 rows are the allocation the section above describes.

## [`Process.ExtractOne`](../../docs/reference/fuzzy/matching/process-extractone.md) against FuzzySharp 7.0.0 (issue #1904)

Machine: the AMD Ryzen 7 8700G named above. Window: `BenchmarkDotNet` 0.15.8, default job,
in-process, 2026-12-09, under the same load. One query of two to four words against phrases of one
to six, no preprocessing on either side; the class refuses a row whose two winners differ in choice
or score.

| choices | scorer | Lodestar | FuzzySharp | FuzzySharp / Lodestar |
| ---: | --- | ---: | ---: | ---: |
| 1,000 | `Ratio` | **10.68 μs**, 168 B | 30.15 μs, 112 B | **2.82** |
| 1,000 | `WRatio` | **265.84 μs**, 371 B | 771.28 μs, 117 B | **2.90** |
| 10,000 | `Ratio` | **71.70 μs**, 168 B | 213.62 μs, 113 B | **2.98** |
| 10,000 | `WRatio` | **1,706.59 μs**, 378 B | 3,540.96 μs, 133 B | **2.07** |

**Both libraries hold the query across the choices; this one also prunes.** A choice whose length
alone says it cannot beat the best score so far is skipped without a scan, and the bar rises as
better choices are found.
