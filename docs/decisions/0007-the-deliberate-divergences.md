---
status: accepted
supersedes: []
amends: []
applies: []
---
# 0007 — The deliberate divergences

**Status:** accepted · **Date:** 2026-12-03

## Context

Every algorithm here is measured against a Python reference and frozen into
`tests/oracles/`, so parity is the default and a difference is an event. Nine records of the
first numbering asked the same question one member at a time: *this member does not answer what
the reference answers — is that allowed?* Two later reviews asked it again: the pre-1.0 review
found the phonetic encoders parting from jellyfish on real words
([#1198](https://github.com/CyrilB1531/lodestar/issues/1198)), and the review after
[#1702](https://github.com/CyrilB1531/lodestar/pull/1702) found `Lodestar.Stats`, aligned with
scipy one test at a time, answering `NaN` for an empty sample in some tests and refusing it in
others, and answering a Shapiro-Wilk constant sample that Royston's own algorithm, AS R94, refuses
as its sixth fault ([#1704](https://github.com/CyrilB1531/lodestar/issues/1704)). scipy's answers on
degenerate input are scipy's choices, made test by test; the method is defined elsewhere. A bare four-digit number names a record of the first numbering, which reads at
`git show 53af23c2:docs/decisions/`; a record of this numbering is always cited as a linked
*decision NNNN*.

The cases fall into three shapes, and the shape is what decides them.

**The reference is wrong in a way it does not state.** `jellyfish` 1.2.1 diverges from the
published definitions on 108 of the 1,522 pairs `hamming.json` holds for `hamming_distance`,
and on 136 of the 1,522 pairs `jaro.json` and `jaro_winkler.json` each hold for
`jaro_similarity` and `jaro_winkler_similarity` — the same 136 — and the cause is inside a Rust
core nobody here can read (`0005`, which first found it on combining marks, emoji and mixed
scripts). `scikit-learn` 1.9.0 raises
`ValueError: math domain error` on `mutual_info_score([], [])`, from an unguarded `log(0)`
eight frames down, with no parameter guard and no docstring note (`0039`).

**The reference's behaviour is unseeded, or it degrades in silence.** `sklearn.cluster.KMeans`
was observed breaking an exact distance tie toward the second centre in one configuration and
the first in another, inside compiled Cython over a BLAS product (`0093`). `tokenizers` 0.23.1
accepts a vocabulary that declares `byte_fallback` without all 256 `<0xXX>` pieces and
degrades per symbol to the unknown token — or, with no `unk_token`, drops the symbol and lets
its neighbours merge across the hole (`0063`). `difflib.SequenceMatcher` applies an
`autojunk` heuristic past 200 elements that is an optimisation of `difflib`, not a property
of the Ratcliff-Obershelp metric (`0006`).

**The reference refuses, or answers, where the answer is the caller's guarantee.** MAPIE 1.5.0
raises when `alpha < 1/(n + 1)`, and under `allow_infinite_bounds=True` returns a *finite*
interval whose half-width is the largest calibration score — narrower than the level asked
for, in exactly the regime where nobody would notice (`0070`). scipy answers `(nan, nan)` with
a warning on a sample its own guard finds degenerate, which under `nan_policy='omit'` would
make one input raise or not according to how it arrived (`0117`), and answers on a degenerate
input where the test's defining document refuses it (#1704).

Two cases sit in this family for the opposite reason, and are kept in the table below because
of it. A strict decode that throws on a byte sequence that is not well-formed UTF-8, where
`tokenizers` substitutes U+FFFD, makes one-id-at-a-time decoding unusable for any text outside
Latin-1, and nothing defends it (`0023`). jellyfish's match rating measures its codex in UTF-8
**bytes** — so `match_rating_codex("並丝七世")` returns a six-character codex from a
four-character word (`0080`) — and measuring characters instead parted from jellyfish on every
input where the two differ, on a behaviour the 1977 description leaves to the implementation
(#1198). Both are the axis running the other way: the reference wins.

## Decision

**Each algorithm follows the document that defines it — the paper or the published algorithm —
and the Python library is the numeric oracle wherever it implements that document** (#1704). Where
the document states a fault, a range or a limit, the code follows it: Shapiro-Wilk refuses fewer
than three values and a range below `1e-19`, and computes past 5000 values, as AS R94 does. Where
the document is silent and the input leaves the statistic undefined — an empty sample, every value
tied, an empty group — the answer is `NaN`, the same whether the input arrived so or was left so by
omission. Where the document is silent and the library answers, the library's answer is the
behaviour: the phonetic encoders follow jellyfish on every input
([decision 0005](0005-the-proof-standard-and-the-oracle-each-family-is-frozen-from.md) (b)).

**Beyond the document, a divergence from the reference is accepted only when reproducing it would
mean reproducing a defect, an unseeded behaviour or a refusal the reference itself does not defend
— otherwise the reference wins and the code is aligned with it.** Treating the library as the
authority on behaviour as well as on numbers loses: its degenerate answers are its own choices,
made one function at a time, and freezing them would freeze their inconsistency.

A departure from a definition the document does state, a tie broken inside a compiled kernel, a
silent degradation into a wrong token stream and a logarithm of zero are all of that kind. A rule
table, a default, a parameter's presence, an exception type and a lossy decode are not: they
are what a caller migrating a script depends on, and they are reproduced even where they look
wrong read on their own.

**Every accepted divergence carries a row in `docs/equivalence.md`, written in the same commit
as the member.** The row states what the reference does and what this does, and a departure that
follows the defining document is stated against that document rather than justified against the
library, so a reader meets the divergence in the mapping table rather than in a stack trace.
Where the corpus cannot hold the case — because the reference produces no value for it — a named
test pins it instead, and that test names this record.

| member | what the reference does | what this does | why the divergence is accepted | record |
| --- | --- | --- | --- | --- |
| [`Hamming.Distance`](../reference/text/distances/hamming-distance.md), [`Jaro.Similarity`](../reference/text/distances/jaro-similarity.md), [`JaroWinkler.Similarity`](../reference/text/distances/jarowinkler-similarity.md) | `jellyfish` 1.2.1 departs from the published definition on 108 of 1,522 corpus pairs for `hamming_distance`, and on the same 136 of 1,522 for `jaro_similarity` and `jaro_winkler_similarity`; it is neither a byte comparison nor an NFC effect | the published definition, over `TextElement.Utf16Unit` or `TextElement.CodePoint`; the oracle is generated from an explicit reference of that definition and records the jellyfish divergence count | an unspecified quirk of a Rust core, reproducible only by copying it; parity holds on every input where jellyfish computes a standard result, pinned by the classic name pairs | `0005` |
| [`RatcliffObershelp.Similarity`](../reference/text/distances/ratcliffobershelp-similarity.md) | `difflib.SequenceMatcher` treats an element occupying more than 1% of positions as junk past 200 elements, changing `ratio()` | `2·M/T` over the recursive pairing, discarding nothing; the oracle is frozen with `autojunk=False` | `autojunk` is an optimisation of `difflib`, not a property of the metric; identical to the default below 200 elements and to `autojunk=False` at any length | `0006` |
| [`MutualInformation.Score`](../reference/metrics/clustering/mutualinformation-score.md) | `mutual_info_score([], [])` raises `ValueError: math domain error` from `log(pi.sum())`, with no guard and no note | returns `0.0`, as every sibling agreement metric answers on an empty input | an unguarded logarithm surfacing, not a designed refusal — it was found by a generator crashing; `mutual_info_score` is `0.0` on every one-class input, and empty is that shape's boundary. The defining-document rule above reaches `Lodestar.Stats` first and the other packages as their reviews reach them; whether an empty labelling is undefined, and so `NaN`, is `Lodestar.Metrics`' review to settle | `0039` |
| [`TokenizerJsonLoader.LoadBpe`](../reference/embeddings/persistence/tokenizerjsonloader-loadbpe.md), `BpeVocabulary` | `tokenizers` 0.23.1 accepts `byte_fallback: true` with a partial `<0xXX>` alphabet and degrades per symbol to `<unk>`, or drops the symbol outright when no `unk_token` is declared; it accepts any `decoder` shape | refuses the load, naming the first missing piece, and reads the `decoder` of such a file strictly — a bare `ByteFallback`, or exactly `Sequence[Replace, ByteFallback, Fuse, Strip]` | the degradation is silent and its output is a wrong token stream; refusing beats embeddings that are quietly wrong, and a complete alphabet also makes the reference's own unknown-token ordering bug unreachable rather than something to reproduce | `0063` |
| [`SplitConformal.Quantile`](../reference/conformal/prediction/splitconformal-quantile.md) at `alpha < 1/(n + 1)` | MAPIE 1.5.0 raises `ValueError`; under `allow_infinite_bounds=True` the regressor returns a finite interval whose half-width is the largest calibration score, and the classifier has no such flag | returns `double.PositiveInfinity` under either [`ConformalQuantileRule`](../reference/conformal/prediction/conformalquantilerule.md), carried to `(-inf, +inf)` by `Interval` and to the full label set by `PredictionSet` | MAPIE's finite answer under-covers silently, in the one regime where the calibration set is already too small for anyone to notice; a package promising finite-sample coverage cannot ship that as its edge case | `0070` |
| [`MatchRatingApproach.Codex`](../reference/text/phonetics/matchratingapproach-codex.md), [`MatchRatingApproach.Compare`](../reference/text/phonetics/matchratingapproach-compare.md) | `jellyfish` 1.2.1 measures the codex in UTF-8 bytes for the six-character truncation, the length-gap check and the minimum-rating lookup, so a codex can grow under truncation and two 2-character codices can be refused a rating | the same: bytes, so `Codex("並丝七世")` is jellyfish's `並丝七丝七世`, and `Compare` answers `null` where jellyfish answers `None` | **not a divergence** — the 1977 description is silent on the unit, so the library's answer is the behaviour; the rule is reproduced from what jellyfish answers, as [decision 0002](0002-provenance-and-the-allowed-references.md) allows | `0080`, #1198 |
| [`KMeans.Fit`](../reference/cluster/partitioning/kmeans-fit.md) on an exact tie | `sklearn.cluster.KMeans(algorithm="lloyd")` assigned the second centre in one measured configuration and the first in another; neither `<` nor `<=` reproduces both | the lowest-indexed centre, `numpy.argmin`'s rule, implemented as a strict `<` over the squared distance | the choice lives in compiled Cython driven by BLAS and cannot be read, only guessed; and the tie is arbitrary in Lloyd's algorithm — a sustained one differs by a relabelling every metric here is invariant to | `0093` |
| [`ShapiroWilk.Test`](../reference/stats/tests/shapirowilk-test.md), [`KruskalWallis.Test`](../reference/stats/tests/kruskalwallis-test.md) under [`NanPolicy.Omit`](../reference/stats/nanpolicy.md); [`ChiSquared.Contingency`](../reference/stats/tests/chisquared-contingency.md) on a `NaN` cell | scipy answers `(nan, nan)` with a warning on a sample omission left degenerate, and `chi2_contingency` carries a `NaN` cell through | omission is a filter and the family's own rules run afterwards, unchanged: a sample it leaves degenerate answers `NaN` where the defining document leaves the statistic undefined — a fully tied pool for Kruskal-Wallis — and is refused where the document refuses it — fewer than three values or a range below `1e-19` for Shapiro-Wilk, AS R94's faults; a contingency cell is a count and its marginals are divided by, so a `NaN` cell raises `ArgumentException` | answering one way only on the path reached through omission would make one degenerate input answer or raise according to how it arrived, which is a worse contract than either answer | `0117`, #1704 |
| [`BpeTokenizer.Decode`](../reference/embeddings/tokenization/bpetokenizer-decode.md) | `tokenizers` decodes lossily — U+FFFD for a byte sequence that is not well-formed — and encodes strictly | the same: U+FFFD on the way out, a lone surrogate still refused on the way in | **not a divergence** — a strict decode throws on 6 of 6 ids for `東京 👋` decoded one at a time, and nothing defends that. The asymmetry is the reference's own, not a policy invented here | `0023` |

## Consequences

- **Each case carries a row in `docs/equivalence.md`**, and a row that states one half of a
  divergence and not the other — a comparison row naming the unit, a codex row silent on it — is
  incomplete until both are stated.
- **A case the reference produces no value for cannot be frozen**, so a named test pins it: MAPIE
  raises where `Quantile` answers an infinity, `tokenizers` accepts every file this loader refuses,
  `scikit-learn` raises on the empty labelling, and scipy answers on an input its defining document
  refuses. A fixture may record the reference's refusal as `null` beside the case.
- **No frozen case may turn on an exact k-means tie.** A fixture that hinges on one is replaced with
  centres the arithmetic decides between.
- **The oracle corpora are generated from an explicit reference of the published definition
  wherever the library is the thing diverging** — `tools/generate_oracles.py` carries that
  reference beside the library call, and `difflib` is called with `autojunk=False`.
- **The defining-document rule reaches `Lodestar.Stats` first, and each other package as its
  review reaches it**; until then a package keeps the answers its rows here and in
  `docs/equivalence.md` state.
- **A degenerate behaviour needs its document read first.** The library's answer is evidence of
  what the document allows, not the rule. A family whose library departs from its document keeps
  the library's corpus for the inputs where the two agree, and states the rest in
  `docs/equivalence.md`.
- **A change in a reference that closes one of these gaps does not reopen the decision by
  itself.** The divergence was never a bet on the reference staying wrong; it was a refusal to
  freeze something unreadable or indefensible. What surfaces such a change is the
  `Oracles are reproducible` job, and what answers it is a new record.
