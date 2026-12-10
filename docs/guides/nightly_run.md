# Nightly benchmark run

<!-- nightly-baseline: 2eef0680004e72bd85552d4f92635edf11e26820 -->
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

- Commit: `2eef0680004e72bd85552d4f92635edf11e26820`
- Previous run: `2eef0680004e72bd85552d4f92635edf11e26820`
- Runner: Linux / X64 (GitHub hosted)

## Failed tonight

These exited with an error, raised, shared a script that failed tonight, or are named by the map and declared by no project; the log's annotation on each says which. The run went on, so the rest are on this page. A failure is not owed: it is selected again only when something it reads changes.

- `TiledCosineTopKBenchmarks`
- `TiledMinHashSignaturesBenchmarks`
- `TiledSparseDenseProductBenchmarks`

## Ratios that moved

Read against `bench/nightly/ratios.csv` by `tools/nightly_series.py`, under the thresholds that script sets. A ratio moves when either side of it does: read its baseline before calling a movement a regression.

No ratio stepped past its noise or drifted over ten days tonight.
