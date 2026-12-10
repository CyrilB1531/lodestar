# Seven package bumps, and the fuzzy and distance paths FuzzySharp 7 outran

**Issues:** [#1904](https://github.com/CyrilB1531/lodestar/issues/1904).
**Status:** written with the work, 2026-12-09.
**Date:** 2026-12-09.

## The problem

Seven references had a newer release: `Microsoft.Extensions.AI.Abstractions` and
`Microsoft.Extensions.VectorData.Abstractions` 11.0.1 → 11.1.0, `Microsoft.Bcl.AsyncInterfaces`
11.0.0 → 11.0.1, `xunit.v3` 4.0.3 → 4.0.4, and, in `bench/` alone, `LuceneSharp.Core`
26.12.8878 → 26.12.9034, `Raffinert.FuzzySharp` 6.0.4 → 7.0.0 and `System.Numerics.Tensors`
11.0.0 → 11.0.1. `System.Text.Json` stays on 10.0.x, as [#1875](https://github.com/CyrilB1531/lodestar/issues/1875)
decided.

FuzzySharp 7 is a rewrite rather than a patch: a matrix call (`Process.Cdist`), held-query
scorers, and the edit distances `Lodestar.Text` races it on. Measured against it on the AMD Ryzen 7
8700G before any change here, short job, Lodestar trailed on `Osa` past one word (503 µs against
16 at 512, 31×), on `Jaro` at 512 (56 µs against 2.3, 24×), on `TokenSetRatio` (489 ns against
240, 2×) and on `PartialRatio` (454 ns against 346, 1.3×), and the matrix and `ExtractOne` had no
held form to race FuzzySharp's.

## The rule

- **Every score is the one the pairwise call returns, bit for bit.** Each path below is a way of
  computing the same integers — an LCS, an edit distance, a match count — through the same final
  expression, so a test compares `DoubleToInt64Bits`, never a tolerance.
- **The matrix holds each query.** `Process.Cdist` under its default scorer builds the equality
  table of each query up to 128 Latin-1 units once and scans every choice against it, a longer or
  wider one going pair by pair; where a vector unit is, queries of at most
  64 Latin-1 units are packed into SIMD lanes by width class (8, 16, 32, 64 bits), two registers
  interleaved, where `(3k − 4) × choices ≥ 100` for the class's k queries: a lane pass costs 4/3 of
  a held row per choice and the tables about 33 held cells, so one query never packs (5,436 ns
  packed against 3,856 held at 256 choices) and two do from 50 choices; a
  `Fuzz.Ratio` table is held from three choices (ExtractOne over one: 72 ns held, 49 not). Under
  `Fuzz.WRatio` each query's sorted tokens are held, and a pair whose ceiling — the length bound
  on the plain ratio, and the largest scale any other term carries — is under the cutoff is not
  scored; it reads 0.0, as a score under the cutoff does.
- **Extraction prunes by the bar the result set raises.** `Extract` with no limit stops a choice
  under the cutoff; with a limit, one whose ceiling cannot pass the heap's least; `ExtractOne`, one
  that cannot pass the best so far. Ties keep their first index, so a choice whose ceiling only
  equals the bar is stopped.
- **Tokens are ranges of the string.** Split where `char.IsWhiteSpace` splits, as `Split(null)`
  does, and sorted by `SequenceCompareTo`, the order `string.CompareOrdinal` gives; up to 32 per
  side on the stack. Repeated tokens are dropped only after every reader of the full list has run.
- **An ASCII needle reads its table by the unit.** `Fuzz.PartialRatio`'s short-needle windows
  index a 129-row table by the character itself, row 128 empty for every unit past ASCII; a needle
  past ASCII keeps the slot translation. A prefix or suffix is offered only where its LCS grew.
- **The distances.** `Osa.Distance` past 64 Latin-1 units runs Hyyrö's blocked recurrence,
  carrying the transposition bit between words; `Jaro` past sixteen units finds each match through
  per-symbol position chains in linear time when the second string is Latin-1; `Hamming` counts equal units a vector at a time;
  `DamerauLevenshtein.Distance` numbers Latin-1 units by a table and keeps its three rows in
  arrays, allocated up to 128 ints wide and rented past that. On .NET 10 the shared prefix and
  suffix of two UTF-16 operands are found a vector at a time.

## Decisions

- **No containment shortcut in `PartialRatio`.** FuzzySharp tests `IndexOf` first; the full-window
  scan already stops at an exact window, and the test costs every pair that is not contained.
- **`Fuzz.Ratio` is left where it is.** It reads 9 ns behind FuzzySharp 7 on the fuzzy class's pair (69.6 against 60.7), in
  `Indel`, which `Lodestar.Fuzzy` reaches through the published `Lodestar.Text` 1.0.0; the
  distance's own row is ahead at 8, 64 and 512.
- **`DamerauLevenshtein`'s rows are arrays, not spans of one buffer.** Three spans are six
  registers, and the inner loop spilled them: 19% slower at 512 units, and zeroing a 1.5 KB stack
  buffer cost more than three small arrays at 8.
- **The matrix's own allocation is left to the runtime.** At 200 a side over phrases of one to six
  words the call reads 0.93× to 0.97× `rapidfuzz`: the scan takes 0.085 ms against the
  reference's 0.178, and the rest is the 320 KB result faulting its fresh large-object pages in.
  A call that fills a buffer the caller keeps would remove it; that is new public API, not a
  kernel.
- **Bench classes, not a corpus file.** The two new incumbent classes, and the rows added to
  `CdistIncumbentBenchmarks` and `IndelPatternBenchmarks`, build their inputs from a seed and check
  agreement with FuzzySharp before the clocks run, as section 15 requires.

## Measured

The numbers, machine and window are in `src/Lodestar.Fuzzy/performance.md` and
`src/Lodestar.Text/performance.md`; `bench/README.md` sections 15 and 56 say how each class runs.

## Settled

- `IsExternalInit`: `Microsoft.Extensions.VectorData.Abstractions` 11.1.0 declares its own on
  `netstandard2.0`, `internal`, so it is invisible here and PolySharp's does not clash with it;
  both target frameworks build clean.
- `System.Text.Json` is not raised (#1875).
- `Lodestar.Fuzzy` compiles against `Lodestar.Text` 1.0.0; the `Text` kernels changed here reach it
  at the next release, and nothing in `Fuzzy` depends on them.
- `DamerauLevenshtein.Distance<T>` and its code-point form read `a`'s ids into an array before the
  recurrence, as the UTF-16 path does, so both share one kernel. It hashes each symbol of `a` once,
  as before, and the `m` ints sit beside the `Dictionary` that path already allocates.
  The array is sized by the longer operand, four bytes a unit, which a long string against a short
  one pays where the rows did not; the kernel reads it once per row, and deriving each id inside the
  loop is what the table replaced.
- `IndelPattern` probes sixteen units at each end on one-word patterns too on .NET 10, where the
  vector trim made the pairwise call 2× faster on 28 shared units; netstandard2.0, whose trim is
  scalar, keeps the two-word gate. The probe costs a 12-unit shared run, which it lets through, up
  to 1.21× the pairwise call at length 4, against 2.08× unprobed at 28. The probe compares the two
  units bounding each end before the run, so a shorter run settles on them.
- FuzzySharp 7's held `Indel` is 6% to 24% ahead of `IndelPattern` on 64 unrelated texts of 4 to
  32 units, about 1.3 ns a text of fixed cost; the scan is the same recurrence, and removing its
  bounds checks measured no change. Disabling the probe recovers about 100 of the 150 ns at 16
  units, which the probe pays back 2× on 28 shared units at each end. The held form stays 0.45 to
  0.52 of the pairwise call there, and the 12 + 12 rows are within 3% to 7% of the incumbent.
- `Osa` and `DamerauLevenshtein` fall back to the generic program on spans their UTF-16 path
  already trimmed; the second trim stops at the first and last unit, which differ.
- `WRatio` on a pair with a repeated token joins the sort ratio before the set ratio deduplicates
  in place, so the set-ratio-of-100 shortcut saves nothing there; copying both lists first would
  cost that pair more than the join it saves only when the set ratio reaches 100.
- `WRatio` holds a query's tokens whatever the choice count: over one choice `ExtractOne` reads
  292 ns and 216 B against `main`'s 296 ns and 592 B, so there is no small-input cost to gate.
- `src/Lodestar.Text/performance.md` keeps the `DamerauLevenshtein` section against F23, re-run on
  2026-12-09, for the memory comparison; the speed incumbent is FuzzySharp 7, and the edit
  distances section names both.
- `Hamming` reads 1% to 6% behind FuzzySharp 7, 0.06 to 0.95 ns at 8 to 512 units, with run
  error 0.1 to 0.4 ns: both compare a register at a time, and the gap is under one nanosecond.
- `Process.Extract` with `limit: 0` still scores every choice before answering `[]`: rapidfuzz does,
  so a scorer or an enumerator that throws still throws.
