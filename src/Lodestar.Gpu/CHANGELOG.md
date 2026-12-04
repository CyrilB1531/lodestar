# Changelog — Lodestar.Gpu

What changed in `Lodestar.Gpu`, one release at a time and newest first. Each entry is one
sentence, the issue and the commit, as [`CONTRIBUTING.md`](https://github.com/CyrilB1531/lodestar/blob/main/CONTRIBUTING.md#definition-of-done)'s item 7 sets out.

Everything before 1.0.0 is in [this file as it stood before the release](https://github.com/CyrilB1531/lodestar/blob/cf480848/src/Lodestar.Gpu/CHANGELOG.md), the [release tags](https://github.com/CyrilB1531/lodestar/tags) and the [closed issues](https://github.com/CyrilB1531/lodestar/issues?q=is%3Aissue+is%3Aclosed+label%3ALodestar.Gpu).

## [Unreleased]

## [1.0.0] — 2026-12-04

### Changed

- `TiledCosineTopK.Search` returns `SearchResult`, the record `EmbeddingIndex.Search` returns, and `GpuSearchResult` is no longer forwarded to `Lodestar.Abstractions`, which drops it. ([#1214](https://github.com/CyrilB1531/lodestar/issues/1214))
- `TiledCosineTopK` selects through a heap per thread merged across the group, reading a query's scores once rather than once per hit, 4.8× faster at 100,000 rows and 1,000 hits. ([#1214](https://github.com/CyrilB1531/lodestar/issues/1214))
- The `Lodestar.*` dependencies' floor is 1.0.0. ([#1109](https://github.com/CyrilB1531/lodestar/issues/1109))

### Fixed

- Before .NET 6 — on .NET Core 3.x and .NET 5, and on legacy Mono, Xamarin and Unity, held there unmeasured, which load the netstandard2.1 build — the refusals of an array past the largest one read those runtimes' bound for elements wider than a byte, `0x7FEFFFFF`, where a count between it and `Array.MaxLength` passed them and failed to allocate. ([#1614](https://github.com/CyrilB1531/lodestar/issues/1614))
- `TiledCosineTopK.Search` refuses hits past one array before any launch, and `TiledSparseDenseProduct.Multiply`'s span overload refuses a product past one array before uploading the block, naming `width`. ([#1576](https://github.com/CyrilB1531/lodestar/issues/1576), [#1577](https://github.com/CyrilB1531/lodestar/issues/1577), [#1578](https://github.com/CyrilB1531/lodestar/issues/1578))
- `TiledMinHashSignatures.Signatures` and `TiledSparseDenseProduct.Multiply` refuse a result larger than one array before launching the kernel, where it failed copying the result back, and the README and pages name bit-parallel edit distance and the package's own performance page. ([#1556](https://github.com/CyrilB1531/lodestar/issues/1556), [#1557](https://github.com/CyrilB1531/lodestar/issues/1557), [#1558](https://github.com/CyrilB1531/lodestar/issues/1558), [#1559](https://github.com/CyrilB1531/lodestar/issues/1559))
- Every kernel and upload refuses a disposed `GpuContext`, and every kernel refuses device data disposed or uploaded to another context, where it launched on a freed or foreign buffer. ([#1214](https://github.com/CyrilB1531/lodestar/issues/1214))
- `DeviceSparseMatrix.Upload` accepts a matrix storing nothing, where ILGPU's array overload threw, and it, `DeviceTokenHashes`, `DeviceTextBlock` and the resident `TiledSparseDenseProduct.Multiply` release the buffers already allocated when a later step fails. ([#1265](https://github.com/CyrilB1531/lodestar/issues/1265))
- `GpuContext.Accelerator` throws `ObjectDisposedException` after `Dispose`, and an OpenCL device reporting GPU together with another type counts as graphics hardware. ([#1512](https://github.com/CyrilB1531/lodestar/issues/1512), [#1516](https://github.com/CyrilB1531/lodestar/issues/1516))
- `DeviceTextBlock.Upload` and `DeviceTokenHashes.Upload` refuse a batch past one array where their sums wrapped, and a test pins the four uploads that release their buffers on failure. ([#1511](https://github.com/CyrilB1531/lodestar/issues/1511), [#1515](https://github.com/CyrilB1531/lodestar/issues/1515))
- The package's comments, pages, csproj and the benchmarks, tests and tools around it state its one edge, its two target frameworks, the gate `performance.md` applies, the measured kernels, the device buffers and the four kernels, and cite no deleted decision. ([#1508](https://github.com/CyrilB1531/lodestar/issues/1508), [#1509](https://github.com/CyrilB1531/lodestar/issues/1509), [#1510](https://github.com/CyrilB1531/lodestar/issues/1510), [#1513](https://github.com/CyrilB1531/lodestar/issues/1513), [#1514](https://github.com/CyrilB1531/lodestar/issues/1514), [#1517](https://github.com/CyrilB1531/lodestar/issues/1517), [#1518](https://github.com/CyrilB1531/lodestar/issues/1518), [#1519](https://github.com/CyrilB1531/lodestar/issues/1519), [#1520](https://github.com/CyrilB1531/lodestar/issues/1520))
