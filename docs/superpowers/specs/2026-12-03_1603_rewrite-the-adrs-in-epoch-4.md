# Rewrite the decision records in epoch 4: fold the amendments, state only decisions

**Issue:** [#1603](https://github.com/CyrilB1531/lodestar/issues/1603).
**Status:** written with the work, 2026-12-03.
**Date:** 2026-12-03.

## The problem

`docs/decisions/` held eleven records for seven axes: `0008` and `0011` amended `0004`, and `0009`
and `0010` each amended `0005` and `0007`. A reader citing an axis had to follow `amended_by` edges
and assemble the decision in force from up to three files. The records also described the code's
state on the day they were written — counts of what ships, pins in force, *drift* bullets, rows
saying a capability was *not written* after it had shipped (#1219) — which an immutable record cannot
keep true.

## Decisions

- **Epoch 4.** `docs/decisions/.numbering-epoch` rises from 3 to 4, which is the one route
  `tools/check_adr_immutable.py` admits for rewriting an accepted record in place. Its comment gains
  an epoch-4 paragraph naming the date, what changed and `5542ac69`, where epoch 3's text reads.
- **Each amendment is folded into the record it amended, and deleted.**
  - `0008` (numpy's legacy generator) becomes `0004`'s rows for the seed and the generator, a
    paragraph stating what is replayed, the options that lost, and a consequence for the raw-output
    corpus.
  - `0011` (vector autoregression, instrumental variables, panel) becomes `0004`'s three rows as
    *written here*, with the #689 v1 scope as their claim on the void and the options that lost.
  - `0009` (the phonetic encoders follow jellyfish whole) becomes `0005`'s phonetics row, and
    `0007`'s match rating row turns into a *not a divergence* row.
  - `0010` (each algorithm follows its defining document) becomes `0007`'s lead decision. `0005`
    gains the reach of a corpus: it proves the numbers, and decides behaviour only where the
    library implements the document.
- **Every record states what is decided, never the code's state.** The edits remove the *drift*
  bullets, the counts of shipped things, the current-pin version columns (a version stays only
  where it qualifies a measurement), the package table of `0003` (`CLAUDE.md` holds it, asserted
  by `tools/check_claude_md_packages.py`) and the *the only member shipping under* sentence;
  `0001`'s `ArtifactLoadOptions` bullet stays as a decision, its *does not yet contain the type*
  reason replaced by `0003` (e)'s. Each record keeps its options and the one that lost. The
  sentence audit below classifies every claim.
- **Citations follow the decision.** Outside `docs/superpowers/specs/`, a citation of `0008` or
  `0011` becomes `0004`, of `0009` becomes `0005`, and of `0010` becomes `0007`, with the link's
  file name, whatever the citation was about. `index.yaml` is regenerated with no edge, the README
  gains an epoch-4 section, and `CLAUDE.md`, `CONTRIBUTING.md`, `tools/README.md`,
  `tools/check_adr_immutable.py`'s docstring and `tools/tests/test_adr_index.py` follow.

## Settled

- **Scope is Cyril's, wider than the issue text** (2026-12-03): the issue predates `0010` and
  `0011`, and both are folded too. Only `0001` to `0007` remain, and `0008` to `0011` stay unused
  in this epoch: `.numbering-epoch` carries `retired in epoch 4: 0008-0011`.
  `tools/check_adr_frontmatter.py` refuses a record under one of them in every clone while the
  file declares epoch 4, and refuses an inverted range; the local `.next-adr` counts them as taken,
  so it hands out `0012` next, and its `shares 3` line says epoch 4 renumbered nothing, so it also
  counts what a branch still on epoch 3 holds. `.next-adr` is local and untracked, so no CI guard
  enforces `shares` (`tools/tests/test_check_adr_frontmatter.py` covers the retirement).
- **`0010`'s rule lives in `0007`, and every citation of `0010` goes there.** The rule decides when
  behaviour departs from the library, which is `0007`'s axis. `0005` carries one paragraph pointing
  at it, so no citation needs to choose between the two.
- **Every citation of `0009` goes to `0005`**, the phonetics row, including the match rating's
  byte-length test, which names both `0005` and `0007`.
- **Specs dated before 2026-12-03 keep their citations**: a citation inside a spec uses the
  numbering of its own date (`CLAUDE.md`). The same holds for links pinned at `53af23c2` in the
  changelogs, which name first-numbering records.
- **Citations of `0003`'s *epoch 3* text stay.** Rule (e) they cite reads the same in epoch 4.
- **Every record is dated 2026-12-03**, the date of its text. The tables keep naming the
  first-numbering record each case came from, and each record says those numbers read at
  `53af23c2`; a case taken after epoch 1 names its issue.
- **`0001` and `0003` state #1739's referencing model**: `ProjectReference` until the packages are
  on nuget.org, and the published-floor model after the first publication. Keeping the floor model
  as the decision while the code follows #1739 would be a record stating something nobody decided
  to keep.
- **`0002` gains `linearmodels`** (NCSA, read from its wheel's `License-Expression`), the reference
  #1155 and #1156 are frozen from; its allowed-references table had omitted it.
- **A bare four-digit number in a record names a first-numbering record; a record of this numbering
  is always cited as a linked *decision NNNN*.** Each record that cites both says so in its
  context.
- **`0004`'s *not written* rows each carry their reopening condition**, taken from the record that
  decided them: a caller for the seed, `MiniBatchKMeans` and iterated GMM, as for the other voids,
  and an eigensolver for spectral clustering, first-numbering `0131`'s condition kept word for word.
- **MinHash, SimHash and the banded LSH index read *written here*** (#602), with their incumbents
  named: epoch 3's `0004` carried `0074`'s *not written* though #602 had written them, and the row
  now states that decision and its reason — the banding solve published, and parity with
  `datasketch` over permutation coefficients that are an input.
- **Sentences the first rewrite lost are restored as they were**: `0003`'s *merging or renaming the
  types two packages both declare is left to 1.0*, `0005`'s `tokenizers` 0.23.1 beside the dropout
  measurement, `0006`'s `nltk` 3.10.1 measurements, and `0010`'s *`Lodestar.Stats` applies it
  first* and *the other packages follow as their reviews reach them* in `0007`. Dropped as
  code-state descriptions: `0006`'s *every corpus metadata block names 3.10.3 … the version in
  force*, and `0010`'s list of which `Lodestar.Stats` members answer `NaN`.
- **`0007` quotes the corpora's own divergence counts**: 108 of 1,522 pairs for `hamming_distance`,
  the same 136 of 1,522 for `jaro_similarity` and `jaro_winkler_similarity`, as
  `docs/equivalence.md`'s three rows now do; epoch 3's 62 of 1241 was an older corpus's.
- **Two phonetics corpora change one metadata string**, `(decision 0009)` to `(decision 0005)`, the
  text the generator writes; regenerated from `/var/tmp`, every other corpus is byte-identical.
- **`THIRD-PARTY-NOTICES.md` gains the seven development references it lacked** — scipy, mapie,
  statsmodels, linearmodels, rake-nltk, keybert, summa — and numpy's full licence expression, each
  read from the pinned package, which is the rule `0002` states. The notices name which source each
  came from: `License-Expression`, the `License` field, the licence text in the wheel, the source
  distribution's licence text (tokenizers' Apache-2.0, whose wheel names only "Apache"), or the
  classifier when the package carries no text (summa).
- **`0001` keeps *`tools/check_version_floor.py` enforces that*, kept by decision** (Cyril,
  2026-12-03). #1739 removed the script while the packages reach each other by
  `ProjectReference`; it comes back for 1.0.0, with the published-floor model the same paragraph
  states.
- **A malformed `retired` line is not flagged, kept by decision** (Cyril, 2026-12-03).
  `tools/check_adr_frontmatter.py` reads `retired in epoch N: AAAA[-BBBB]` and refuses an inverted
  range; a line in another spelling retires nothing and raises nothing.
- **Specs dated before 2026-12-03 keep their numbers, and their links to `0001`–`0011` are
  pinned** to `https://github.com/CyrilB1531/lodestar/blob/5542ac69/docs/decisions/<file>`, the way
  the changelogs pin `53af23c2`: none is a dead relative link, and none opens the epoch-4 text
  where the spec quotes the epoch-3 one. This spec and the documents outside `specs/` link the
  live files.
- **`0007`'s `MutualInformation.Score` row states the rule's reach**: the defining-document rule
  reaches `Lodestar.Stats` first and the other packages as their reviews reach them, `0010`'s own
  scope, so the empty labelling's `0.0` waits for `Lodestar.Metrics`' review.
- **No package changelog entry.** The change is documentation and comments: no shipped behaviour
  or API moves.

## Sentence audit

Each of the eleven records at `5542ac69` (`0001` to `0011`) is split into its claims — every
sentence, table row and list item — and each claim is classified against the epoch-4 text:
**kept** (where it now reads, reworded or not), **folded** (into which record), **restored** (lost
by an earlier pass of this rewrite and put back, as it was where possible), **superseded** (a later
decision replaced it, named), **removed: code state** (quoted why it describes the code, a pin or a
count rather than a decision), or **removed: context, no decision** (a status line, the history of
a merge, or what another record held before it was rewritten). A claim carrying a decision that is
neither kept nor folded is a loss; this pass restored nine of them (claims 13, 20, 24, 25, 26, 152,
153, 278 and 475), and earlier passes four more, marked in their rows.

546 claims: 375 kept, 68 folded, 9 restored, 5 superseded, 49 removed as code state, 40 removed as
context with no decision.

| # | record | claim | outcome | where, or why |
| --- | --- | --- | --- | --- |
| 0 | `0001` | Status: accepted · Date: 2026-09-20 | removed: context, no decision | status line; record re-dated 2026-12-03 |
| 1 | `0001` | Four choices were made before the second package existed, and every package since has been written under th… | kept | 0001 Context |
| 2 | `0001` | They are merged here from 0001, 0002, 0011, 0012 and 0055, restated as what is true today rather than as wh… | removed: code state | "restated as what is true today": a claim about the text's freshness |
| 3 | `0001` | Each was a choice between live options. | kept | 0001 Context |
| 4 | `0001` | net8.0 (LTS) was the brief's suggestion and netstandard2.0 was declined once before being taken. | kept | 0001 Context |
| 5 | `0001` | The comparison unit could have been the UTF-16 unit, the code point or the grapheme cluster. | kept | 0001 Context |
| 6 | `0001` | Persistence could have been BinaryFormatter, a third-party serializer or a hand-written reader, and the rep… | kept | 0001 Context |
| 7 | `0001` | Every package multi-targets net10.0 and netstandard2.0, and the two builds expose the same public API (0001). | kept | 0001 Decision, first paragraph |
| 8 | `0001` | netstandard2.0 reaches equivalent behaviour through conditional compilation, never a reduced surface; it wi… | kept | 0001 Decision, first paragraph |
| 9 | `0001` | Gaps are closed in a fixed order: | kept | 0001 Decision, first paragraph |
| 10 | `0001` | PolySharp compile-time polyfills, then System.Memory 4.6.3 and System.Numerics.Vectors 4.6.1 referenced onl… | kept | 0001 Decision; the pins 4.6.3 and 4.6.1 removed as state (the lock moves them) |
| 11 | `0001` | Executables — tests, benchmarks — stay on net10.0: | kept | 0001 Decision |
| 12 | `0001` | netstandard2.0 is a contract, not a runtime. | kept | 0001 Decision |
| 13 | `0001` | The one deliberate behavioural split is VectorMath.Dot, Vector&lt;T&gt; on net10 and a scalar loop b | restored | 0001 Decision, restored verbatim after the first rewrite generalised it |
| 14 | `0001` | - Drift. 0001 says "the three libraries". | removed: code state | *Drift* bullet: counts what exists today (eighteen packages); 0003 (b) holds the Gpu floor rule |
| 15 | `0001` | There are eighteen packages now, seventeen of them on net10.0;netstandard2.0 and Lodestar.Gpu on net10.0;ne… | removed: code state | *Drift* bullet: counts what exists today (eighteen packages); 0003 (b) holds the Gpu floor rule |
| 16 | `0001` | The comparison unit is the UTF-16 code unit by default, and the code point on request (0002). | kept | 0001 Decision, comparison unit |
| 17 | `0001` | A Python str iterates code points and a .NET string iterates UTF-16 code units, so a character outside the… | kept | 0001 Decision, comparison unit |
| 18 | `0001` | TextElement.Utf16Unit is 0 and therefore the default: allocation-free, and in agreement with Python for all… | kept | 0001 Decision, comparison unit |
| 19 | `0001` | TextElement.CodePoint is offered on every affected algorithm and costs one pooled decode pass per operand;… | kept | 0001 Decision, comparison unit |
| 20 | `0001` | Grapheme clusters are deferred — they need segmentation, they allocate, and no targeted Python library offe… | restored | 0001 Decision, "deferred" restored after the first rewrite read "not offered" |
| 21 | `0001` | Lone surrogates are preserved at their unit value, like a Python str, rather than throwing. | kept | 0001 Decision |
| 22 | `0001` | A persisted artifact is one versioned JSON document, written and read with System.Text.Json (0011). | kept | 0001 Decision |
| 23 | `0001` | A loaded file is untrusted input, so BinaryFormatter and polymorphic deserialization are out, and so is the… | kept | 0001 Decision |
| 24 | `0001` | System.Text.Json is the single deliberate exception to the no-external-dependency rule: in-box from net8.0,… | restored | 0001 Decision, restored with the two packages named; the pin 10.0.12 removed as state |
| 25 | `0001` | tools/check_nuspec_dependencies.py asserts exactly that per target framework, and THIRD-PARTY-NOTICES.md re… | restored | 0001 Decision, restored |
| 26 | `0001` | What the exception buys is not a dependency avoided but a hand-written JSON parser with a security boundary… | restored | 0001 Decision, restored verbatim |
| 27 | `0001` | The contract the format carries: | kept | 0001 Decision, the format's contract |
| 28 | `0001` | row: \| header \| $schema names the artifact kind and version is numbered per artifact \| | kept | 0001 Decision, the format's contract |
| 29 | `0001` | row: \| unknown properties \| rejected, naming the property — ignoring them loads a model nobody saved \| | kept | 0001 Decision, the format's contract |
| 30 | `0001` | row: \| a single double \| shortest round-trippable form on net10, invariant "G17" on netstandard2.0 \| | kept | 0001 Decision, the format's contract |
| 31 | `0001` | row: \| non-finite values \| refused on write, and refused again on read of the raw-bits block \| | kept | 0001 Decision, the format's contract |
| 32 | `0001` | row: \| the idf vector \| one base64 string of little-endian IEEE-754 bits, decoded by the same library \| | kept | 0001 Decision, the format's contract |
| 33 | `0001` | row: \| the vocabulary \| stays a plain JSON array of strings: it is what a person reads \| | kept | 0001 Decision, the format's contract |
| 34 | `0001` | row: \| escaping \| JavaScriptEncoder.UnsafeRelaxedJsonEscaping, since accented tokens are the ordinary cas… | kept | 0001 Decision, the format's contract |
| 35 | `0001` | row: \| bounds \| vocabulary 1 000 000, token 1024 chars, JSON depth 32, 256 MiB total, array 1 000 000 \| | kept | 0001 Decision, the format's contract |
| 36 | `0001` | row: \| API \| Save(Stream), Save(string), static Load(…, ArtifactLoadOptions?), async counterparts \| | kept | 0001 Decision, the format's contract |
| 37 | `0001` | Every count read from a file sizes a buffer, so every count is checked before use and exceeding a limit is… | kept | 0001 Decision, the format's contract |
| 38 | `0001` | A stream passed in is never disposed; the path overloads own the FileStream they open. | kept | 0001 Decision, the format's contract |
| 39 | `0001` | The artifact gets a binary sidecar only once a block can be ingested whole, and that condition is the decis… | kept | 0001 Decision, the sidecar |
| 40 | `0001` | Measured on the persistence corpus, 10 000 × 384 with ids: the .npy block plus head is 15 469 135 bytes aga… | kept | 0001 Decision, the sidecar |
| 41 | `0001` | But rebuilding the index vector by vector cost 17.973 ms, slower than the artifact it would replace, so the… | kept | 0001 Decision, the sidecar |
| 42 | `0001` | The precondition is now met — EmbeddingIndex.FromBlock and FromOwnedBlock shipped un | removed: code state | "The precondition is now met ... and the sidecar itself has not": what has shipped |
| 43 | `0001` | Each publishable package declares its own version in a sibling Version.props, and reaches a sibling through… | superseded | the PackageReference half by #1739: 0001 now states ProjectReference until the first publication and the floor model after it |
| 44 | `0001` | A repository-wide &lt;Version&gt; republished packages at a number describing no change in them. | kept | 0001 Decision, versioning |
| 45 | `0001` | The file holds a named property, LodestarTextVersion and its siblings, because three places need the number… | kept | 0001 Decision, versioning |
| 46 | `0001` | The floor is chosen, not tracked — Lodestar.Text is pinned at 0.6.0 there while src/Lodestar.Text/Version.p… | kept | 0001 Decision keeps "raised as a semver decision"; the 0.6.0 / 0.6.1 example removed as state |
| 47 | `0001` | A declared version never equals one already on the feed, and tools/check_version_floor.py enforces that. | kept | 0001 Decision, kept by decision (the script returns for 1.0.0, spec Settled) |
| 48 | `0001` | LodestarUseProjectRefs=true is the local editing loop and is never set by CI, which asserts the shipped pat… | superseded | by #1739, which removed `LodestarUseProjectRefs` |
| 49 | `0001` | Tags are &lt;PackageId&gt;/v&lt;Version&gt;; the tag says which declared version to release and never sets it. | kept | 0001 Decision |
| 50 | `0001` | A version tool — MinVer, Nerdbank.GitVersioning, GitVersion — was declined because all three derive a numbe… | kept | 0001 Decision |
| 51 | `0001` | - Drift. 0012 records "exactly one inter-project reference under src/"; there are sixteen edges now. | removed: code state | *Drift* bullet: counts edges and an exception #1739 retired |
| 52 | `0001` | Its rule that no src/ project carries a ProjectReference has one documented exception, Lodestar.Stats.TimeS… | removed: code state | *Drift* bullet: counts edges and an exception #1739 retired |
| 53 | `0001` | - Both builds are executed, not merely compiled. The .NetStandard.Tests mirrors link the same test sources… | kept | 0001 Consequences |
| 54 | `0001` | SetTargetFramework does not cross a PackageReference — NuGet resolves package assets against the mirror's o… | kept | 0001 Consequences |
| 55 | `0001` | - The net10.0 packages remain dependency-free, so the README's claim holds where most consumers read it, wi… | kept | 0001 Consequences, limited to the core packages (review) |
| 56 | `0001` | - A cross-package change is two pull requests and a release, not one branch: a change to Lodestar.Text is n… | superseded | by #1739: a two-package change is one branch until the first publication |
| 57 | `0001` | CHANGELOG.md stays one file with per-package headings. | superseded | the per-package `src/<Package>/CHANGELOG.md` files replaced the one-file changelog |
| 58 | `0001` | - The sample judges the packed packages only under an isolated NUGET_PACKAGES, because the global packages… | kept | 0001 Consequences |
| 59 | `0001` | - The pre-rename names survive in one place that matters. 0011 and 0012 were written when the project was D… | removed: code state | "`DataNetUseProjectRefs` is `LodestarUseProjectRefs` today": names what the code is called now |
| 60 | `0001` | That string is part of the artifact contract — changing it stops every file already written from loading —… | kept | 0001 Decision, the `$schema` string as part of the contract |
| 61 | `0001` | - ArtifactLoadOptions is still declared once per package, in Lodestar.Text.Persistence and Lodestar.Embeddi… | kept | 0001 Consequences, phrased as a decision; "an edge onto a published package that does not yet contain the type" removed as state, replaced by 0003 (e)'s reason |
| 62 | `0001` | The reading helpers behind it are shared, as internal types in Lodestar.Internal.Persistence under src/Shar… | kept | 0001 Consequences |
| 63 | `0002` | Status: accepted · Date: 2026-09-20 | removed: context, no decision | status line |
| 64 | `0002` | This repository is published on GitHub and on nuget.org, which is distribution under every licence involved… | kept | 0002 Context |
| 65 | `0002` | Five records settled the question one occasion at a time: | kept | 0002 Context |
| 66 | `0002` | 0003 set the project's own licence and the allowed-source rule; 0010 chose Snowball over the nltk corpus fo… | kept | 0002 Context |
| 67 | `0002` | They are merged here, with each library's licence re-read from the wheel installed against tools/requiremen… | kept | 0002 Context |
| 68 | `0002` | Three things the pins say that the merged records do not, found while re-reading them: | removed: code state | findings about the pins and the notices on the day they were read (off-by-one citations, six missing rows, numpy's expression); the notices are fixed in this change |
| 69 | `0002` | - tools/requirements.txt cites decision 0098 for the scikit-survival refusal and decision 0090 for the snow… | removed: code state | findings about the pins and the notices on the day they were read (off-by-one citations, six missing rows, numpy's expression); the notices are fixed in this change |
| 70 | `0002` | The records are 0099 and 0091; 0098 is the normal quantile and 0090 is Finnish. | removed: code state | findings about the pins and the notices on the day they were read (off-by-one citations, six missing rows, numpy's expression); the notices are fixed in this change |
| 71 | `0002` | The pins are right, the citations are off by one. | removed: code state | findings about the pins and the notices on the day they were read (off-by-one citations, six missing rows, numpy's expression); the notices are fixed in this change |
| 72 | `0002` | - THIRD-PARTY-NOTICES.md's development-only table names fourteen libraries and misses six that are pinned a… | removed: code state | findings about the pins and the notices on the day they were read (off-by-one citations, six missing rows, numpy's expression); the notices are fixed in this change |
| 73 | `0002` | - numpy's wheel declares BSD-3-Clause AND 0BSD AND MIT AND Zlib AND CC0-1.0, for the components it vendors;… | removed: code state | findings about the pins and the notices on the day they were read (off-by-one citations, six missing rows, numpy's expression); the notices are fixed in this change |
| 74 | `0002` | Every term in that expression is permissive, so the rule below is satisfied either way. | removed: code state | findings about the pins and the notices on the day they were read (off-by-one citations, six missing rows, numpy's expression); the notices are fixed in this change |
| 75 | `0002` | Lodestar is Apache-2.0, and a reference library may be read for its behaviour only — its inputs, its output… | kept | 0002 Decision |
| 76 | `0002` | Sources rank, in order of preference: published papers and pseudo-code, which are not protectable; textbook… | kept | 0002 Decision |
| 77 | `0002` | What crosses over is the observable behaviour and analogous naming, never the source. | kept | 0002 Decision |
| 78 | `0002` | Running such a library to generate test data creates no claim over the output, and the corpora under tests/… | kept | 0002 Decision |
| 79 | `0002` | Read from each installed wheel's METADATA, not from PyPI's field — 0075 found that field unreliable and 009… | kept | 0002 Decision |
| 80 | `0002` | Versions are the pins in tools/requirements.txt, tools/requirements-nodeps.txt and the resolved lock. | kept | 0002 Decision, the pin is read again on each new pin |
| 81 | `0002` | row: \| rapidfuzz \| 3.14.6 \| MIT \| 0003 \| | kept | 0002 allowed references, the pinned-version column removed as state |
| 82 | `0002` | row: \| jellyfish \| 1.2.1 \| MIT \| 0003 \| | kept | 0002 allowed references, the pinned-version column removed as state |
| 83 | `0002` | row: \| textdistance \| 4.6.3 \| MIT \| 0003 \| | kept | 0002 allowed references, the pinned-version column removed as state |
| 84 | `0002` | row: \| scikit-learn \| 1.9.0 \| BSD-3-Clause \| 0003 \| | kept | 0002 allowed references, the pinned-version column removed as state |
| 85 | `0002` | row: \| scipy \| 1.18.1 (lock) \| BSD-3-Clause \| 0082, for the Kolmogorov dispatch table \| | kept | 0002 allowed references, the pinned-version column removed as state |
| 86 | `0002` | row: \| doublemetaphone \| 1.2 \| Artistic-2.0 \| 0075 \| | kept | 0002 allowed references, the pinned-version column removed as state |
| 87 | `0002` | row: \| nltk \| 3.10.3 \| Apache-2.0 — the code only, never the corpora \| 0008; bounded by 0010 \| | kept | 0002 allowed references, the pinned-version column removed as state |
| 88 | `0002` | row: \| snowballstemmer \| 3.1.1 \| BSD-3-Clause \| 0091 \| | kept | 0002 allowed references, the pinned-version column removed as state |
| 89 | `0002` | row: \| tokenizers \| 0.23.2 \| Apache-2.0 \| 0017 \| | kept | 0002 allowed references, the pinned-version column removed as state |
| 90 | `0002` | row: \| sentencepiece \| 0.2.2 \| Apache-2.0 \| 0013 \| | kept | 0002 allowed references, the pinned-version column removed as state |
| 91 | `0002` | row: \| numpy \| 2.5.3 \| BSD-3-Clause and four other permissive terms \| 0003's rule \| | kept | 0002 allowed references, the pinned-version column removed as state |
| 92 | `0002` | row: \| mapie \| 1.5.0 \| BSD-3-Clause \| 0070, applied again by 0143 \| | kept | 0002 allowed references, the pinned-version column removed as state |
| 93 | `0002` | row: \| statsmodels \| 0.15.0 \| BSD-3-Clause \| 0096 \| | kept | 0002 allowed references, the pinned-version column removed as state |
| 94 | `0002` | row: \| lifelines \| 0.30.3 \| MIT \| 0099 \| | kept | 0002 allowed references, the pinned-version column removed as state |
| 95 | `0002` | row: \| rank-bm25 \| 0.2.2 \| Apache-2.0 \| 0003's rule (#573) \| | kept | 0002 allowed references, the pinned-version column removed as state |
| 96 | `0002` | row: \| datasketch \| 2.0.0 \| MIT \| 0108 \| | kept | 0002 allowed references, the pinned-version column removed as state |
| 97 | `0002` | row: \| simhash \| 2.1.2 \| MIT \| 0003's rule (#602) \| | kept | 0002 allowed references, the pinned-version column removed as state |
| 98 | `0002` | row: \| rake-nltk \| 1.0.6 \| MIT \| 0077 \| | kept | 0002 allowed references, the pinned-version column removed as state |
| 99 | `0002` | row: \| keybert \| 0.9.0, --no-deps \| MIT \| 0078 \| | kept | 0002 allowed references, the pinned-version column removed as state |
| 100 | `0002` | row: \| summa \| 1.2.0, --no-deps \| MIT \| 0077 \| | kept | 0002 allowed references, the pinned-version column removed as state |
| 101 | `0002` | difflib is read too, and is not pinned: it is CPython's standard library, under the PSF licence, and arrive… | kept | 0002 |
| 102 | `0002` | Every library above is a development dependency — none is referenced by a shipped package, and none is redi… | kept | 0002 |
| 103 | `0002` | row: \| python-Levenshtein \| GPL \| 0003 — not transcribed, and not even run to generate oracles, as a mat… | kept | 0002 refusals |
| 104 | `0002` | row: \| abydos \| GPL \| 0003's rule, applied \| | kept | 0002 refusals |
| 105 | `0002` | row: \| scikit-survival \| GPL-3.0-or-later, from its PyPI license_expression \| 0099 — the reason on file… | kept | 0002 refusals |
| 106 | `0002` | scikit-survival is the nearest survival reference in any language, and NuGet had none at all on 2026-09-09. | kept | 0002 refusals |
| 107 | `0002` | It was still refused, and lifelines (MIT) took the oracle. | kept | 0002 refusals, present tense |
| 108 | `0002` | The Snowball stop-word lists (0010). BSD-3-Clause, five languages — French, German, Italian, Portuguese, Sp… | kept | 0002 exceptions and hard rules |
| 109 | `0002` | They are the exception to read but do not redistribute: they are the one resource the packages ship rather… | kept | 0002 exceptions and hard rules |
| 110 | `0002` | The exception covers those five files and nothing else. | kept | 0002 exceptions and hard rules |
| 111 | `0002` | StopWords.English stays scikit-learn's 318-word list, for the stop_words="english" parity it promises, and… | kept | 0002 exceptions and hard rules |
| 112 | `0002` | The Llama-2 tokenizer.json (0084). The LLAMA 2 COMMUNITY LICENSE AGREEMENT is not an OSI licence and not pe… | kept | 0002 exceptions and hard rules |
| 113 | `0002` | The exception is this artifact alone and does not relax the list above: the Agreement, its notice and its a… | kept | 0002 exceptions and hard rules |
| 114 | `0002` | Every future non-permissive source needs its own record; this one grants nothing by analogy. | kept | 0002 exceptions and hard rules |
| 115 | `0002` | - Never transcribe GPL-licensed code. Implement from the published algorithm description. | kept | 0002 exceptions and hard rules |
| 116 | `0002` | Reading a reference implementation to diagnose one failing case is diagnosis; deriving the implementation f… | kept | 0002 exceptions and hard rules |
| 117 | `0002` | This is why the stemmers and the phonetic encoders are original implementations, and the oracle is what pro… | kept | 0002 exceptions and hard rules |
| 118 | `0002` | - Never commit model weights. Test fixtures are small and synthetic; a vocabulary is fetched against a pinn… | kept | 0002 hard rules; the four script names generalised to `tools/fetch_*.py` |
| 119 | `0002` | - Adding a reference means reading its licence out of the wheel and its transitive graph the same way — 009… | kept | 0002 Consequences |
| 120 | `0002` | A blank field is not a licence and is not a refusal either. | kept | 0002 Consequences |
| 121 | `0002` | - A new reference lands in tools/requirements.txt (or tools/requirements-nodeps.txt, under 0078's closure t… | kept | 0002 Consequences |
| 122 | `0002` | The six omissions named in the Context are a debt against that rule, not a relaxation of it. | removed: code state | "The six omissions named in the Context are a debt": a state the notices no longer carry |
| 123 | `0002` | - A source that is not permissive is refused unless a record argues it, artifact by artifact, and records t… | kept | 0002 Consequences |
| 124 | `0002` | - A branch-selection question settled by reading a permissive reference's own dispatch — rather than a form… | kept | 0002 Consequences; the `Internal/Kolmogorov.cs` pointer removed as state, replaced by "the comment at the code it decides" |
| 125 | `0002` | - Shipped resources are attributed where they ship; development references are attributed for traceability… | kept | 0002 Consequences |
| 126 | `0003` | Status: accepted · Date: 2026-09-24 | removed: context, no decision | status line |
| 127 | `0003` | Seventeen records decided, one lot at a time, where a capability lives and what it may carry: | kept | 0003 Context |
| 128 | `0003` | 0016 put the metrics outside the text package, 0071 moved CsrMatrix out from under it, 0076 stated the tier… | kept | 0003 Context |
| 129 | `0003` | Read singly they answer one lot each; read together they are one axis, and this record is that axis. | kept | 0003 Context |
| 130 | `0003` | This is the record's second text, written in numbering epoch 3. The first, dated 2026-09-20, drew Lodestar.… | removed: context, no decision | the epoch-3 history of the record's own text; README's epoch sections carry it, and (e)'s third alternative keeps the exchange rule as a loser |
| 131 | `0003` | That line is replaced by (e) below. | removed: context, no decision | the epoch-3 history of the record's own text; README's epoch sections carry it, and (e)'s third alternative keeps the exchange rule as a loser |
| 132 | `0003` | The same pass drops the table of edges the first text carried: it stated sixteen while the graph held seven… | removed: context, no decision | the epoch-3 history of the record's own text; README's epoch sections carry it, and (e)'s third alternative keeps the exchange rule as a loser |
| 133 | `0003` | #1103 carries the rewrite; the first text reads at 9f9406c5. | removed: context, no decision | the epoch-3 history of the record's own text; README's epoch sections carry it, and (e)'s third alternative keeps the exchange rule as a loser |
| 134 | `0003` | tools/check_nuspec_dependencies.py's EXPECTED is the authority on the shipped graph, because dotnet pack de… | kept | 0003 Context |
| 135 | `0003` | Each edge is asserted there per target framework and per version range, and CLAUDE.md's count follows it un… | kept | 0003 Context |
| 136 | `0003` | A split is licensed by a distinct dependency profile, a distinct audience or a distinct release cadence, ne… | kept | 0003 (a) |
| 137 | `0003` | 0016 applied it before the vocabulary existed. | kept | 0003 (a) |
| 138 | `0003` | A confusion matrix takes int labels and double weights and would work identically for a model that never sa… | kept | 0003 (a) |
| 139 | `0003` | 0096 applied it to ordinary least squares against ten hypothesis-test families: a caller who wants a regres… | kept | 0003 (a) |
| 140 | `0003` | The same test refuses a package three times, which is what keeps it a test rather than a habit: | kept | 0003 (a) |
| 141 | `0003` | - 0111 measured the generalized linear model against all three criteria and found none distinct — the same… | kept | 0003 (a) |
| 142 | `0003` | It ships beside the OLS it was built next to. | kept | 0003 (a), "belongs beside" |
| 143 | `0003` | - 0119 put the explained variance in Lodestar.Decomposition rather than Lodestar.Preprocessing, because the… | kept | 0003 (a) |
| 144 | `0003` | - 0124 kept the Cox model in Lodestar.Survival: its caller holds the same censored durations a Kaplan-Meier… | kept | 0003 (a) |
| 145 | `0003` | A core package carries no external dependency (0076). | kept | 0003 (b) |
| 146 | `0003` | A satellite carries the one dependency that is its whole reason to be a package, and is named for it. | kept | 0003 (b) |
| 147 | `0003` | The interop tier is Lodestar.Extensions.&lt;Dependency&gt;, and it may take a dependency a core package ref… | kept | 0003 (b) |
| 148 | `0003` | 0076 turned the tier table into a rule a script can check: | kept | 0003 (b) |
| 149 | `0003` | OnnxTextEmbedder left Lodestar.Embeddings for a Lodestar.Onnx named after Microsoft.ML.OnnxRuntime, so dotn… | kept | 0003 (b), as the rule it set; the move itself is history |
| 150 | `0003` | The netstandard2.0 polyfills and System.Text.Json are not external dependencies for this rule: they are shi… | kept | 0003 (b) |
| 151 | `0003` | 0089 settled the case where the two halves of the rule pull apart. | kept | 0003 (b) |
| 152 | `0003` | Lodestar.Decomposition refused MathNet.Numerics on freshness because it was choosing a dependency to comput… | restored | 0003 (b), restored verbatim after the first rewrite generalised them |
| 153 | `0003` | Lodestar.Extensions.MathNet takes the same dependency because it is choosing one to convert to: its entire… | restored | 0003 (b), restored verbatim after the first rewrite generalised them |
| 154 | `0003` | What a satellite may not do is reach for a stale dependency to implement something. | kept | 0003 (b) |
| 155 | `0003` | A framework floor is a permission, not an obligation. Lodestar.Onnx, Lodestar.Extensions.MathNet and Lodest… | kept | 0003 (b), generalised to the floor rule; which package ships which pair is state |
| 156 | `0003` | Lodestar.Gpu is the one package that does not: | kept | 0003 (b), generalised to the floor rule; which package ships which pair is state |
| 157 | `0003` | ILGPU publishes no netstandard2.0 asset, which is an absence upstream rather than a gap a polyfill closes,… | kept | 0003 (b), generalised to the floor rule; which package ships which pair is state |
| 158 | `0003` | 0101 read the first fact and jumped to net10.0 alone; 0103 amended it, and the shipped truth is net10.0;net… | kept | 0003 (b): net10.0;netstandard2.1 for ILGPU, `0101`'s first answer as the loser |
| 159 | `0003` | Nothing under src/ may depend on Lodestar.Gpu, so the SIMD path stays the only path a netstandard2.0 caller… | kept | 0003 (b) |
| 160 | `0003` | An internal layer opens one member at a time, each time a second package names it, because publishing later… | kept | 0003 (c) |
| 161 | `0003` | 0081 kept Lodestar.Stats' numerical layer internal and refused a public Lodestar.Stats.Special namespace: e… | kept | 0003 (c) |
| 162 | `0003` | It wrote its own escape hatch, and 0095 spent it — four members, Distributions.StudentSf, [ | kept | 0003 (c), the members named by what they are; `0095` as the precedent |
| 163 | `0003` | 0097 and 0098 apply that rule without amending it: | kept | 0003 (c) |
| 164 | `0003` | Distributions.ChiSquaredSf for the log-rank test, and Distributions.NormalQuantile | kept | 0003 (c) |
| 165 | `0003` | 0124 is the same rule read from the other side: the Cox table needed two tails, both already public, so not… | kept | 0003 (c) |
| 166 | `0003` | Publishing is also where a member's name is tested. | kept | 0003 (c) |
| 167 | `0003` | Both quantiles turned out to be inverse survival functions internally, returning the opposite sign to the p… | removed: code state | "Both quantiles turned out to be inverse survival functions internally": what the code computes; the rule it set (a published member carries the printed tables' sign) is kept |
| 168 | `0003` | A function published this way stays in the package that owns it, and its neighbour takes an edge: the numer… | kept | 0003 (c) |
| 169 | `0003` | A member another Lodestar package publishes is depended on, not copied; where depending would make a cycle,… | kept | 0003 (d) |
| 170 | `0003` | 0071 is the move: | kept | 0003 (d) |
| 171 | `0003` | CsrMatrix and SparseNorm left Lodestar.Text because a package wanting a sparse matrix and two products woul… | kept | 0003 (d) |
| 172 | `0003` | 0138 is the precedent for the ordinary case — RobustScaler(unit_variance=True) divides by a normal quantile… | kept | 0003 (d) |
| 173 | `0003` | 0139 applied it the same week for CsrMatrix, and recorded the thing worth recording: | kept | 0003 (d) |
| 174 | `0003` | a second edge in the same package inside one lot needed no fresh argument, while a first edge from another… | kept | 0003 (d) |
| 175 | `0003` | An edge costs four declarations: the EXPECTED entry in tools/check_nuspec_dependencies.py, CLAUDE.md's tabl… | kept | 0003 (d), the `.csproj` reference per decision 0001 (#1739) |
| 176 | `0003` | Because the floor names a published version, the depended-on package ships before the consumer's next relea… | kept | 0003 (d), after the first publication |
| 177 | `0003` | An edge is not a decision, and this record does not list them. The first text did, and counted itself among… | kept | 0003 (d); "The first text did" is history |
| 178 | `0003` | A new edge — a first one from its package or not — earns a record only when it changes a rule stated here. | kept | 0003 (d) |
| 179 | `0003` | Lodestar.Abstractions holds the public types, enums, interfaces and data-transfer objects the packages decl… | kept | 0003 (e) |
| 180 | `0003` | Interface members may be abstract; none may have a body. | kept | 0003 (e) |
| 181 | `0003` | The test runs on the IL, not on a reading of the source, so it is a rule rather than a judgement. | kept | 0003 (e) |
| 182 | `0003` | One exception by name: | kept | 0003 (e) |
| 183 | `0003` | CsrMatrix, SparseNorm, the products 0071 moved with them and the ElementWise helper that implements those p… | kept | 0003 (e) |
| 184 | `0003` | CsrMatrix.CreateUnchecked, the factory Lodestar.Text's vectorizers call to skip a validation their output d… | kept | 0003 (e) |
| 185 | `0003` | No other type in the package carries logic. | kept | 0003 (e) |
| 186 | `0003` | Lodestar.Abstractions grants no InternalsVisibleTo — to Lodestar.Text or to its own tests. | kept | 0003 (e) |
| 187 | `0003` | A package every other one depends on cannot also let one of them read its internals: the grant is what forc… | kept | 0003 (e) |
| 188 | `0003` | A type keeps its namespace and changes its assembly. Lodestar.Stats.NanPolicy is compiled into Lodestar.Abst | kept | 0003 (e) |
| 189 | `0003` | TypeForwardedTo(typeof(NanPolicy))]. | kept | 0003 (e) |
| 190 | `0003` | An unchanged full name is what lets a forwarder keep both binary and source compatibility, and it spares th… | kept | 0003 (e); the three names removed as state (which types two packages declare today) |
| 191 | `0003` | Only CsrMatrix and SparseNorm live in the Lodestar.Abstractions namespace. | kept | 0003 (e) |
| 192 | `0003` | What stays in its package: a result with no public constructor, whose construction is the algorithm's; a da… | kept | 0003 (e); the examples (`OlsOptions` until its validation is detached, `TTestResult`, `WordPieceVocabulary`) removed as state |
| 193 | `0003` | Three alternatives lost: | kept | 0003 (e) alternatives |
| 194 | `0003` | - Flattening into the Lodestar.Abstractions namespace. A changed full name defeats a forwarder, so every mo… | kept | 0003 (e) alternatives |
| 195 | `0003` | - Keeping the exchange rule. A type's home would depend on whether a second package had named it yet, and i… | kept | 0003 (e) alternatives |
| 196 | `0003` | - Admitting data types that validate. The package would carry code, and "no code" would stop being somethin… | kept | 0003 (e) alternatives |
| 197 | `0003` | Merging or renaming the types two packages both declare is left to 1.0. | kept | 0003 (e), restored by the second pass |
| 198 | `0003` | The default pair is net10.0;netstandard2.0; only the exception is listed. | removed: code state | "The eighteen packages" table: what each package holds today; CLAUDE.md holds it, asserted by `tools/check_claude_md_packages.py`. Row 216's Gpu rule is kept in (b) |
| 199 | `0003` | row: \| Lodestar.Abstractions \| core \| the public data types the packages declare, under their own namesp… | removed: code state | "The eighteen packages" table: what each package holds today; CLAUDE.md holds it, asserted by `tools/check_claude_md_packages.py`. Row 216's Gpu rule is kept in (b) |
| 200 | `0003` | row: \| Lodestar.Text \| core \| distances, phonetics, set similarity, stemmers, tokenizers, sparse vectori… | removed: code state | "The eighteen packages" table: what each package holds today; CLAUDE.md holds it, asserted by `tools/check_claude_md_packages.py`. Row 216's Gpu rule is kept in (b) |
| 201 | `0003` | row: \| Lodestar.Embeddings \| core \| sub-word tokenizers, the batch encoding pipeline, pooling, the SIMD… | removed: code state | "The eighteen packages" table: what each package holds today; CLAUDE.md holds it, asserted by `tools/check_claude_md_packages.py`. Row 216's Gpu rule is kept in (b) |
| 202 | `0003` | row: \| Lodestar.Fuzzy \| core \| fuzz., process.extract, blocking deduplication \| \| | removed: code state | "The eighteen packages" table: what each package holds today; CLAUDE.md holds it, asserted by `tools/check_claude_md_packages.py`. Row 216's Gpu rule is kept in (b) |
| 203 | `0003` | row: \| Lodestar.Metrics \| core \| classification, regression, clustering and ranking metrics \| \| | removed: code state | "The eighteen packages" table: what each package holds today; CLAUDE.md holds it, asserted by `tools/check_claude_md_packages.py`. Row 216's Gpu rule is kept in (b) |
| 204 | `0003` | row: \| Lodestar.Conformal \| core \| split conformal intervals and prediction sets \| \| | removed: code state | "The eighteen packages" table: what each package holds today; CLAUDE.md holds it, asserted by `tools/check_claude_md_packages.py`. Row 216's Gpu rule is kept in (b) |
| 205 | `0003` | row: \| Lodestar.Decomposition \| core \| truncated SVD and NMF over a CsrMatrix, the Householder QR, the v… | removed: code state | "The eighteen packages" table: what each package holds today; CLAUDE.md holds it, asserted by `tools/check_claude_md_packages.py`. Row 216's Gpu rule is kept in (b) |
| 206 | `0003` | row: \| Lodestar.Cluster \| core \| k-means by Lloyd's algorithm over a row-major span \| \| | removed: code state | "The eighteen packages" table: what each package holds today; CLAUDE.md holds it, asserted by `tools/check_claude_md_packages.py`. Row 216's Gpu rule is kept in (b) |
| 207 | `0003` | row: \| Lodestar.Preprocessing \| core \| scaling, encoding, imputation and the cross-validation splitters,… | removed: code state | "The eighteen packages" table: what each package holds today; CLAUDE.md holds it, asserted by `tools/check_claude_md_packages.py`. Row 216's Gpu rule is kept in (b) |
| 208 | `0003` | row: \| Lodestar.Stats \| core \| the hypothesis tests, and the tail members 0095, 0097 and 0098 published… | removed: code state | "The eighteen packages" table: what each package holds today; CLAUDE.md holds it, asserted by `tools/check_claude_md_packages.py`. Row 216's Gpu rule is kept in (b) |
| 209 | `0003` | row: \| Lodestar.Stats.Regression \| core \| ordinary, weighted and generalized least squares with the infe… | removed: code state | "The eighteen packages" table: what each package holds today; CLAUDE.md holds it, asserted by `tools/check_claude_md_packages.py`. Row 216's Gpu rule is kept in (b) |
| 210 | `0003` | row: \| Lodestar.Stats.TimeSeries \| core \| the autocorrelation functions, Ljung-Box, augmented Dickey-Ful… | removed: code state | "The eighteen packages" table: what each package holds today; CLAUDE.md holds it, asserted by `tools/check_claude_md_packages.py`. Row 216's Gpu rule is kept in (b) |
| 211 | `0003` | row: \| Lodestar.Survival \| core \| Kaplan-Meier, Nelson-Aalen, the log-rank test and the Cox model 0124 k… | removed: code state | "The eighteen packages" table: what each package holds today; CLAUDE.md holds it, asserted by `tools/check_claude_md_packages.py`. Row 216's Gpu rule is kept in (b) |
| 212 | `0003` | row: \| Lodestar.Onnx \| satellite \| OnnxTextEmbedder, and the reason the tier exists: Microsoft.ML.OnnxRu… | removed: code state | "The eighteen packages" table: what each package holds today; CLAUDE.md holds it, asserted by `tools/check_claude_md_packages.py`. Row 216's Gpu rule is kept in (b) |
| 213 | `0003` | row: \| Lodestar.Extensions.AI \| interop \| the ONNX embedding path behind IEmbeddingGenerator; carries Mi… | removed: code state | "The eighteen packages" table: what each package holds today; CLAUDE.md holds it, asserted by `tools/check_claude_md_packages.py`. Row 216's Gpu rule is kept in (b) |
| 214 | `0003` | row: \| Lodestar.Extensions.MathNet \| interop \| CsrMatrix to and from Math.NET's sparse matrix; carries M… | removed: code state | "The eighteen packages" table: what each package holds today; CLAUDE.md holds it, asserted by `tools/check_claude_md_packages.py`. Row 216's Gpu rule is kept in (b) |
| 215 | `0003` | row: \| Lodestar.Extensions.VectorData \| interop \| an in-process VectorStore with hybrid search; carries… | removed: code state | "The eighteen packages" table: what each package holds today; CLAUDE.md holds it, asserted by `tools/check_claude_md_packages.py`. Row 216's Gpu rule is kept in (b) |
| 216 | `0003` | row: \| Lodestar.Gpu \| satellite \| ILGPU kernels over device-resident matrices and text; no src/ project… | removed: code state | "The eighteen packages" table: what each package holds today; CLAUDE.md holds it, asserted by `tools/check_claude_md_packages.py`. Row 216's Gpu rule is kept in (b) |
| 217 | `0003` | The graph is tools/check_nuspec_dependencies.py's EXPECTED, floors included, since an edge with the wrong f… | kept | 0003 Context and Consequences |
| 218 | `0003` | Two edges carry a reason worth keeping here, because they are the ones the rules above were written from: | kept | 0003 (d): `0071`'s move and `0138`'s precedent |
| 219 | `0003` | Lodestar.Text → Lodestar.Abstractions is 0071's move, and Lodestar.Preprocessing → Lodestar.Stats is 0138's… | kept | 0003 (d): `0071`'s move and `0138`'s precedent |
| 220 | `0003` | Nothing takes an edge into Lodestar.Gpu, as (b) requires. | kept | 0003 (b) |
| 221 | `0003` | - tools/check_nuspec_dependencies.py's EXPECTED remains the authority: an unexpected dependency fails as lo… | kept | 0003 Consequences |
| 222 | `0003` | CLAUDE.md's package table and edge count follow it, and tools/check_claude_md_packages.py fails when they d… | kept | 0003 Consequences |
| 223 | `0003` | - Counts in the merged records of the first numbering were right on their dates and are not today — 0076's… | removed: code state | counts the first-numbering records carried, right on their dates and not today |
| 224 | `0003` | This record states none, for the same reason. | removed: code state | counts the first-numbering records carried, right on their dates and not today |
| 225 | `0003` | - 0101's title and decision sentence — Lodestar.Gpu targets net10.0 alone — is the claim 0103 amended, and… | kept | 0003 (b): the amended truth and `netstandard2.0` not offered |
| 226 | `0003` | netstandard2.0 is still absent upstream and still not offered. | kept | 0003 (b): the amended truth and `netstandard2.0` not offered |
| 227 | `0003` | - 0016 is written throughout in the repository's former DataNet. naming; every package it names ships as Lo… | removed: context, no decision | the former DataNet naming of `0016` |
| 228 | `0003` | Its reasoning is unaffected. | removed: context, no decision | the former DataNet naming of `0016` |
| 229 | `0003` | - A new edge, and a further member published from Lodestar.Stats' numerical layer to a named caller, are ro… | kept | 0003 Consequences |
| 230 | `0003` | - (e) moves 94 types, and every package that declared one takes an edge to Lodestar.Abstractions, which the… | removed: code state | "(e) moves 94 types": a count of one migration; the rule's price is kept as the next claim |
| 231 | `0003` | From then on, changing a moved type is a two-package change, which is the price of the rule. | kept | 0003 Consequences |
| 232 | `0003` | - A namespace now spans two assemblies, so whatever reads a namespace's types — the reference gate, the sam… | kept | 0003 Consequences |
| 233 | `0004` | Status: accepted · Date: 2026-09-20 | removed: context, no decision | status line |
| 234 | `0004` | This project's thesis is a claim about .NET, and a claim about .NET has to be checked rather than assumed. | kept | 0004 Context |
| 235 | `0004` | Nineteen records answered it one capability at a time — the tokenizer, the sparse decomposition, the explai… | kept | 0004 Context |
| 236 | `0004` | This record is the axis, with one row per capability decided. | kept | 0004 Context |
| 237 | `0004` | The method the nineteen converged on, in the order it is applied: | kept | 0004 method |
| 238 | `0004` | 1. | kept | 0004 method |
| 239 | `0004` | Check this repository first. A roadmap once proposed a metrics phase that had already shipped. | kept | 0004 method |
| 240 | `0004` | 2. | kept | 0004 method |
| 241 | `0004` | Read the incumbent's exported surface, never its README. A MetadataLoadContext over the package's own assem… | kept | 0004 method, `tools/survey.cs` kept |
| 242 | `0004` | A search of NuGet alone closed two lots that a reading then reopened, and reopened two the search had left… | kept | 0004 method |
| 243 | `0004` | 3. | kept | 0004 method |
| 244 | `0004` | Read the licence from the package, not from the repository, and record an empty search rather than omitting… | kept | 0004 method |
| 245 | `0004` | 4. | kept | 0004 method |
| 246 | `0004` | Name the target frameworks. A library that installs only on net8.0 answers nothing for the netstandard2.0 h… | kept | 0004 method |
| 247 | `0004` | 5. | kept | 0004 method |
| 248 | `0004` | Date the reading. Every verdict below was taken between 2026-08-30 and 2026-09-16, and each is a statement… | kept | 0004 method step 5, extended to rows dated by their issue |
| 249 | `0004` | Three of the nineteen corrected an earlier one, which is why the method has the shape it has. | kept | 0004 Context |
| 250 | `0004` | 0074 replaced 0059's NuGet searches with a reading of what the packages export. | kept | 0004 Context |
| 251 | `0004` | 0129 withdrew three absence claims this repository was publishing, amending 0105 and 0116. | kept | 0004 Context |
| 252 | `0004` | 0140 measured 0060's question on a named machine and reversed its direction. | kept | 0004 Context |
| 253 | `0004` | What follows states the corrected truth, not the first one. | kept | 0004 Context, "the corrected verdict" |
| 254 | `0004` | Native code is written only where .NET has no maintained equivalent at the reference's parity, and no Pytho… | kept | 0004 Decision, three questions |
| 255 | `0004` | Measured package by package, that gap is consistently the apparatus around a computation rather than the co… | kept | 0004 Decision, three questions |
| 256 | `0004` | A capability is decided by three questions, in this order. | kept | 0004 Decision, three questions |
| 257 | `0004` | Is there a free, permissively licensed, maintained .NET incumbent at the reference's parity, on every frame… | kept | 0004 Decision, three questions |
| 258 | `0004` | Accord's GLM is complete and LGPL-2.1. | kept | 0004 Decision, three questions |
| 259 | `0004` | Numerics.NET carries the time-series diagnostics and is commercial. | kept | 0004 Decision, three questions |
| 260 | `0004` | NumFlat's PCA and Gaussian mixture are MIT and install on net8.0 alone. | kept | 0004 Decision, three questions |
| 261 | `0004` | cs-glm has a real stack and cannot be consumed as published. | kept | 0004 Decision, three questions |
| 262 | `0004` | Cortex.TimeSeries' ARIMA returns a pure autoregression's coefficients under an ARIMA name. | kept | 0004 Decision, three questions |
| 263 | `0004` | Each is a different reason, and none of them is a judgement of quality. | kept | 0004 Decision, three questions |
| 264 | `0004` | Is there a parity target that pins its own answer at the tolerance a corpus is compared at? The corpora agr… | kept | 0004 Decision, three questions |
| 265 | `0004` | A reference whose own optimisers disagree with each other by more than that cannot be frozen: what a corpus… | kept | 0004 Decision, three questions |
| 266 | `0004` | This is what separates the multinomial logit from the ordered model, and PanelOLS from MixedLM, with no app… | kept | 0004 Decision, three questions |
| 267 | `0004` | Is there a caller? A void that is real, provable and unclaimed is recorded and left. | kept | 0004 Decision, three questions |
| 268 | `0004` | Publishing later is always available; unpublishing is not. | kept | 0004 Decision, three questions |
| 269 | `0004` | row: \| tokenizer.json and spiece.model loading \| written here \| no .NET tokenizer reads the artefact a u… | kept | 0004 table |
| 270 | `0004` | row: \| the encode kernels behind that loader \| written here, and behind the incumbent \| ordinary code lo… | kept | 0004 table; "behind the incumbent" removed as state (a container measurement of today's speed), "held to the incumbent's speed" kept as the decision |
| 271 | `0004` | row: \| sparse truncated SVD and NMF over a CsrMatrix \| written here \| Math.NET's QR and SVD are dense an… | kept | 0004 table |
| 272 | `0004` | row: \| a portable seed for that draw \| not written \| reproducing MT19937 buys parity the explicit Ω alre… | folded | 0004 table, the seed row, with #1157's generator row beside it |
| 273 | `0004` | row: \| dense PCA projection \| delegated to Microsoft.ML on every target, NumFlat on net8.0 and above \| M… | kept | 0004 table |
| 274 | `0004` | row: \| the variance a component explains \| written here \| ML.NET's PCA exports fourteen members and no e… | kept | 0004 table |
| 275 | `0004` | row: \| the ten hypothesis-test families \| written here \| Meta.Numerics carries eight of them on netstand… | kept | 0004 table |
| 276 | `0004` | row: \| the generalized linear model and its table \| written here \| Accord ships the whole thing under LG… | kept | 0004 table |
| 277 | `0004` | row: \| HC0–HC3 robust covariances \| written here, before the rest of the tail \| the package sells the in… | kept | 0004 table |
| 278 | `0004` | row: \| WLS, GLS, negative binomial, Gamma \| written here, in that order, each opening when the one before… | restored | 0004 table, "in that order, each opening when the one before ships" restored |
| 279 | `0004` | row: \| the multinomial logit \| written here \| Accord's is the one incumbent and is LGPL-2.1; statsmodels… | kept | 0004 table |
| 280 | `0004` | row: \| the ordered model \| not written, void recorded \| nothing in .NET fits one, and the reference defi… | kept | 0004 table |
| 281 | `0004` | row: \| regularised fits — lasso, ridge, elastic net \| delegated to Microsoft.ML's LBFGS trainers, with th… | kept | 0004 table |
| 282 | `0004` | row: \| mixed and hierarchical models \| not written, void recorded \| no .NET package fits one, free or co… | kept | 0004 table |
| 283 | `0004` | row: \| time-series forecasting, seasonality and anomaly detection \| delegated to Microsoft.ML.TimeSeries… | kept | 0004 table |
| 284 | `0004` | row: \| the time-series diagnostics — ACF, PACF, Ljung-Box, ADF, KPSS, seasonal decomposition \| written he… | kept | 0004 table |
| 285 | `0004` | row: \| ARIMA, SARIMAX, state-space estimation \| not written, void recorded \| no free incumbent estimates… | kept | 0004 table |
| 286 | `0004` | row: \| vector autoregression \| not written, and the one of the four that could be \| VAR(...).fit(p) is e… | folded | 0004 table, rows rewritten *written here* from 0011 |
| 287 | `0004` | row: \| instrumental variables — 2SLS, LIML, two-step GMM \| not written; no incumbent, writable at parity… | folded | 0004 table, rows rewritten *written here* from 0011 |
| 288 | `0004` | row: \| panel estimators — PanelOLS, BetweenOLS, FirstDifferenceOLS, RandomEffects \| not written; no incum… | folded | 0004 table, rows rewritten *written here* from 0011 |
| 289 | `0004` | row: \| k-means \| written here \| ahead of both free incumbents on the machine below, and the only other f… | kept | 0004 table |
| 290 | `0004` | row: \| DBSCAN \| written here \| the one free .NET DBSCAN is planar: its Point carries X and Y and nothing… | kept | 0004 table |
| 291 | `0004` | row: \| agglomerative clustering \| written here, with Aglomera as its measured incumbent \| Aglomera cover… | kept | 0004 table |
| 292 | `0004` | row: \| HDBSCAN \| delegated to HdbscanSharp \| MIT, netstandard2.0, released 2025 \| 0131 \| | kept | 0004 table |
| 293 | `0004` | row: \| Gaussian mixture and k-medoids \| delegated to NumFlat on net8.0; the mixture is a scoped gap below… | kept | 0004 table |
| 294 | `0004` | row: \| MiniBatchKMeans \| not written \| its batches are drawn inside the fit and no parameter hands them… | kept | 0004 table, with its reopening condition (review) |
| 295 | `0004` | row: \| spectral clustering \| not written until an eigensolver exists \| it needs the leading eigenvectors… | kept | 0004 table, its condition kept word for word |
| 296 | `0004` | row: \| KFold, StratifiedKFold, train_test_split \| written here, first of the preprocessing lots \| no .NE… | kept | 0004 table |
| 297 | `0004` | row: \| scalers, encoders and the imputer \| written here \| ML.NET has all of them and welds each to an ID… | kept | 0004 table |
| 298 | `0004` | row: \| SMOTE and imbalanced resampling \| not written, void recorded \| the emptiest square on the board a… | kept | 0004 table |
| 299 | `0004` | row: \| the kNN dot kernel \| written here \| ahead of TensorPrimitives by 3–7× on one named machine and be… | kept | 0004 table |
| 300 | `0004` | row: \| MinHash, LSH and SimHash \| not written \| the sketch, the banded index and the threshold-to-(b, r)… | superseded | *not written* was 0074's; #602 wrote the three on 2026-09-10, and the row states that decision |
| 301 | `0004` | row: \| BM25 over an in-memory CsrMatrix \| written here \| the Block-Max WAND top-k the lot was proposed f… | kept | 0004 table |
| 302 | `0004` | row: \| keyword extraction — RAKE, TextRank, MMR \| written here \| a C# YAKE exists and is not written; a… | kept | 0004 table |
| 303 | `0004` | row: \| BK-tree \| written here; VP-tree kNN delegated to vptree \| vptree is generic over any metric and t… | kept | 0004 table |
| 304 | `0004` | A ratio belongs to the machine and the window it was taken in, and to nothing else. | kept | 0004 Where each measurement holds |
| 305 | `0004` | - The kNN kernel, twice, in opposite directions. On a hosted runner — 4 cores, AVX2, .NET 10.0.11, three ro… | kept | 0004 Where each measurement holds |
| 306 | `0004` | On an AMD Ryzen 7 8700G (AVX-512), Ubuntu 26.04.1, .NET 10.0.12, pinned to one core, five runs of nine, our… | kept | 0004 Where each measurement holds |
| 307 | `0004` | Neither machine is declared the true one; both readings are why the kernel stays. | kept | 0004 Where each measurement holds |
| 308 | `0004` | - Clustering, one machine. AMD Ryzen 7 8700G, default job: Lloyd's iterations from the same centres 1.52–3.… | kept | 0004 Where each measurement holds |
| 309 | `0004` | Every pair agreed on the centres before it was timed. | kept | 0004 Where each measurement holds |
| 310 | `0004` | - The tokenizers, no machine. Microsoft.ML.Tokenizers encoded the same artefacts in 54.33 ms against our 11… | kept | 0004 Where each measurement holds |
| 311 | `0004` | Those are container timings and carry no machine, so the ratios are not published as speeds; the allocation… | kept | 0004 Where each measurement holds |
| 312 | `0004` | - Agreement, which needs no machine. Over the same Ω, a step-by-step reimplementation of randomized_svd rep… | kept | 0004 Where each measurement holds |
| 313 | `0004` | ML.NET's LBFGS trainers reach statsmodels' regularised optimum with the same zeros, 1.8e-5 apart because th… | kept | 0004 Where each measurement holds |
| 314 | `0004` | The two-sided normal p-value is ChiSquaredSf(z², 1) exactly, agreeing with scipy at 1.8e-16 at z = 0.5 and… | kept | 0004 Where each measurement holds |
| 315 | `0004` | - A delegation is a promise to keep reading. Microsoft.ML.TimeSeries has a 6.0.0 preview out; if it grows a… | kept | 0004 Consequences; "has a 6.0.0 preview out" removed as state of an outside package |
| 316 | `0004` | That is the cost of delegating to something alive, and it is cheaper than duplicating it. | kept | 0004 Consequences |
| 317 | `0004` | - An absence claim is the fragile half of every row above. Three of them were false when 0129 went looking,… | removed: code state | "Three of them were false when 0129 went looking": a past state of other documents |
| 318 | `0004` | A claim that nothing exists is corrected where it is published, not only here. | kept | 0004 Consequences |
| 319 | `0004` | - A commercial incumbent is named, never delegated to. A migration row recommends what a reader can install… | kept | 0004 Consequences |
| 320 | `0004` | Nothing is timed or fitted under a trial licence. | kept | 0004 Consequences |
| 321 | `0004` | - Every not written row carries its reopening condition, and it is a caller rather than a gap: the ordered… | kept | 0004 Consequences, the list extended to every *not written* row |
| 322 | `0004` | - A verdict of delegated moves a row in docs/equivalence.md and in docs/migration/, in the same commit as t… | kept | 0004 Consequences |
| 323 | `0005` | Status: accepted · Date: 2026-09-20 | removed: context, no decision | status line |
| 324 | `0005` | Twelve records decided one thing between them: what this repository accepts as a proof of behaviour, and wh… | kept | 0005 Context |
| 325 | `0005` | They were written where the question arose — 0007 at Metaphone, 0013 and 0014 at SentencePiece, 0017, 0034… | kept | 0005 Context |
| 326 | `0005` | This record is that answer, and the twelve are removed with it. | removed: context, no decision | "the twelve are removed with it": the merge itself |
| 327 | `0005` | Python is a development dependency and never a runtime one. | kept | 0005 |
| 328 | `0005` | Every corpus under tests/oracles/ is generated by tools/generate_oracles.py against libraries pinned by has… | kept | 0005 |
| 329 | `0005` | The Oracles are reproducible job regenerates and compares numbers, not bytes (tools/compare_oracles.py). | kept | 0005 |
| 330 | `0005` | The standard is a value frozen from the canonical reference into tests/oracles/.json and replayed against t… | kept | 0005 |
| 331 | `0005` | A row in docs/equivalence.md lands in the same commit as the member it maps. | kept | 0005 |
| 332 | `0005` | Where no seed can be frozen, a distributional comparison is admissible (0034). | kept | 0005 |
| 333 | `0005` | Over many encodes of a fixture, the set of reachable outputs and their frequencies are a property of the al… | kept | 0005 |
| 334 | `0005` | It is the weaker instrument — it proves a distribution rather than a behaviour, and it wants a large sample… | kept | 0005 |
| 335 | `0005` | The consequence is the point of stating it: | kept | 0005 |
| 336 | `0005` | "no deterministic implementation reproduces it" describes such a behaviour, it does not excuse refusing it. | kept | 0005 |
| 337 | `0005` | BPE dropout is measured to have no seed at all (tokenizers draws from Rust's thread_rng, which random.seed… | kept | 0005 (a), `tokenizers` 0.23.1 restored by the second pass |
| 338 | `0005` | A single file that declares it reopens the question. | kept | 0005 (a) |
| 339 | `0005` | A member may ship with no oracle only when all three of these hold, and it must carry all three (0036): | kept | 0005 (a) |
| 340 | `0005` | 1. | kept | 0005 (a) |
| 341 | `0005` | No reference exists to freeze. The canonical library does not implement it — not that the reference is inco… | kept | 0005 (a) |
| 342 | `0005` | If one appears later, the exception is retired and the member joins the corpus. | kept | 0005 (a) |
| 343 | `0005` | 2. | kept | 0005 (a) |
| 344 | `0005` | Its definition is pinned by tests that state each choice. A member without a reference has variants, and th… | kept | 0005 (a) |
| 345 | `0005` | 3. | kept | 0005 (a) |
| 346 | `0005` | The documentation says it is not verified against a reference — on the member's reference page, and in its… | kept | 0005 (a) |
| 347 | `0005` | A reader learns this from the documentation, never from a surprise. | kept | 0005 (a) |
| 348 | `0005` | ReciprocalRank is the only member shipping under that exception, and the count is the measure: a second cit… | removed: code state | "`ReciprocalRank` is the only member shipping under that exception": a count of today's members; the rule (each spending counted) is kept |
| 349 | `0005` | 0075 declined to spend it on Double Metaphone once two independent implementations were measured to agree o… | kept | 0005 (a) |
| 350 | `0005` | Versions are today's, read from tools/requirements.lock.txt. | kept | 0005 (b): versions read from the lock; a version kept where it qualifies a measurement |
| 351 | `0005` | row: \| SentencePiece / Unigram \| sentencepiece 0.2.2 \| Frozen over XLM-R's real 250 002-piece vocabulary… | kept | 0005 (b) rows, pinned versions removed as state |
| 352 | `0005` | row: \| The precompiled normalizer \| sentencepiece 0.2.2, plus tests/oracles/custom_norm.model's three han… | kept | 0005 (b) rows, pinned versions removed as state |
| 353 | `0005` | row: \| BPE, byte-level and classic \| tokenizers 0.23.2 \| End-to-end, token for token, over GPT-2's vendo… | kept | 0005 (b) rows, pinned versions removed as state |
| 354 | `0005` | row: \| BPE encode speed \| Microsoft.ML.Tokenizers 2.0.0's CodeGenTokenizer — a .NET incumbent, not a Pyth… | kept | 0005 (b) row; "`BpeBenchmarks` keeps `Unigram` as its baseline" removed as state, the 2x bar kept as the loser |
| 355 | `0005` | row: \| WordPiece from a vocab.txt \| tokenizers 0.23.2 \| VocabTxtLoader sets BasicTokenization, so the ro… | kept | 0005 (b) row, phrased as what a `vocab.txt` load does |
| 356 | `0005` | row: \| Soundex, NYSIIS, Metaphone, match rating \| jellyfish 1.2.1 \| Soundex and NYSIIS take the shared r… | folded | superseded by #1198 (0009): 0005 (b)'s phonetics row now bounds the claim by every input |
| 357 | `0005` | row: \| Double Metaphone \| doublemetaphone 1.2 \| A second phonetics oracle because jellyfish 1.2.1 export… | kept | 0005 (b) rows |
| 358 | `0005` | row: \| RAKE \| rake-nltk 1.0.6 \| The stop-word list is passed in, never downloaded: RakeOptions.StopWords… | kept | 0005 (b) rows |
| 359 | `0005` | row: \| TextRank \| summa 1.2.0, hash-pinned in tools/requirements-nodeps.txt \| Numerical parity at the sa… | kept | 0005 (b) rows |
| 360 | `0005` | row: \| MMR \| keybert 0.9.0, hash-pinned in tools/requirements-nodeps.txt and installed --no-deps \| mmr.j… | kept | 0005 (b) rows |
| 361 | `0005` | row: \| Split conformal \| mapie 1.5.0 \| ConformalQuantileRule.Ceiling — k = ceil((n + 1)(1 - alpha)) — is… | kept | 0005 (b) rows |
| 362 | `0005` | row: \| every other family — metrics, decomposition, cluster, preprocessing, stats, regression, time series… | kept | 0005 (b) rows |
| 363 | `0005` | - The twelve records this replaces are deleted. | removed: context, no decision | the merge and an outdated citation hint ("0152 (b)") |
| 364 | `0005` | Cite this one with its section — "0152 (b), the BPE row" — rather than a number that no longer resolves. | removed: context, no decision | the merge and an outdated citation hint ("0152 (b)") |
| 365 | `0005` | - The version column is read from the lock file, not from memory. Two figures have moved since the records… | kept | 0005 Consequences, "a version is read from the lock file" |
| 366 | `0005` | 0007, 0013 and 0017 named no version at all; today's are jellyfish 1.2.1, sentencepiece 0.2.2 and tokenizer… | removed: code state | which version each record named and which pin is current |
| 367 | `0005` | summa and keybert are pinned in tools/requirements-nodeps.txt rather than the lock, which is why 0077's ver… | removed: code state | which version each record named and which pin is current |
| 368 | `0005` | - Adding an oracle library is a decision and not a convenience: it is pinned by hash, attributed in THIRD-P… | kept | 0005 Consequences |
| 369 | `0005` | - The three traps CLAUDE.md records still apply to every regeneration: run the generator from a working dir… | kept | 0005 Consequences |
| 370 | `0005` | - A divergence found against a reference is aligned in code where it can be. | kept | 0005 Consequences |
| 371 | `0005` | What lands here is what cannot be: a behaviour that is the reference's own defect, an implementation detail… | kept | 0005 Consequences |
| 372 | `0005` | Each such row is one line in the table above and one row in docs/equivalence.md. | kept | 0005 Consequences |
| 373 | `0006` | Status: accepted · Date: 2026-09-20 | removed: context, no decision | status line |
| 374 | `0006` | Lodestar.Text.Stemming ships sixteen stemmers: the Porter algorithm of 1980 and fifteen Snowball languages. | removed: code state | "ships sixteen stemmers": a count of today's classes |
| 375 | `0006` | Each is an original implementation of a published algorithm — never a transcription of a reference implemen… | kept | 0006 Context |
| 376 | `0006` | Which library, and what happens when that library and the published description disagree, is one question a… | kept | 0006 Context |
| 377 | `0006` | The published description and the reference implementation part on four kinds of difference, and the eight… | kept | 0006 Context |
| 378 | `0006` | The reference's rule tables. Italian's step 1 replaces enza/enze with te where the prose gives ente, so esi… | kept | 0006 Context |
| 379 | `0006` | Danish's published R1 has an apostrophe clause that nltk's shared Scandinavian region routine has not, so p… | kept | 0006 Context |
| 380 | `0006` | Finnish's step 3 ends on a failed condition everywhere except siin, den, tten and seen — the four long spel… | kept | 0006 Context |
| 381 | `0006` | Russian's adjectival table misspells one pair in 234, so рискующая reaches рискующ (0086). | kept | 0006 Context |
| 382 | `0006` | All four follow the reference: parity with the library a user migrates from is the contract, and a rule tab… | kept | 0006 Context |
| 383 | `0006` | The reference's representation, leaking through its output. nltk's Russian runs on a Roman transliteration… | kept | 0006 Context |
| 384 | `0006` | nltk's Romanian keeps R1, R2 and RV as strings sliced before step 0 and refreshed in only some branches, wh… | kept | 0006 Context |
| 385 | `0006` | Neither is followed: matching them means porting the reference implementation rather than the algorithm, wh… | kept | 0006 Context |
| 386 | `0006` | The reference is missing part of the algorithm. nltk's Hungarian omits ő and ű from its vowel set and től,… | kept | 0006 Context |
| 387 | `0006` | nltk's French implements an older revision — no elision, no ë/ï, no -oux, -aise or ni- — and differs from t… | kept | 0006 Context |
| 388 | `0006` | An omission that covers a letter class or a rule set is not a divergence worth freezing. | kept | 0006 Context |
| 389 | `0006` | The reference is not a function. nltk's Arabic stemmer keeps is_verb, is_noun, is_defined and a dozen succe… | kept | 0006 Context |
| 390 | `0006` | A corpus cut from a shared instance would freeze the word list's order, and no thread-safe implementation c… | kept | 0006 Context |
| 391 | `0006` | A stemmer is oracled by nltk, whose rule tables win over the published description where the two part but w… | kept | 0006 Decision |
| 392 | `0006` | Which reference a corpus froze is readable from the corpus: every tests/oracles/snowball_.json carries the… | kept | 0006 Decision |
| 393 | `0006` | row: \| Arabic \| snowballstemmer 3.1.1 \| nltk's Arabic is stateful across calls, carries rules the descri… | kept | 0006 table; pinned versions removed as state; Arabic's "outside `SnowballWorkerBase`" removed as class structure |
| 394 | `0006` | row: \| Danish \| nltk 3.10.3 \| R1 is set the standard way and floored at three, with no apostrophe clause… | kept | 0006 table; pinned versions removed as state; Arabic's "outside `SnowballWorkerBase`" removed as class structure |
| 395 | `0006` | row: \| Dutch \| nltk 3.10.3 \| no recorded divergence — the default \| — \| | kept | 0006 table; pinned versions removed as state; Arabic's "outside `SnowballWorkerBase`" removed as class structure |
| 396 | `0006` | row: \| English (Porter2) \| nltk 3.10.3 \| no recorded divergence — the default \| — \| | kept | 0006 table; pinned versions removed as state; Arabic's "outside `SnowballWorkerBase`" removed as class structure |
| 397 | `0006` | row: \| English (Porter 1980) \| nltk 3.10.3, mode=ORIGINAL_ALGORITHM \| no recorded divergence — the defau… | kept | 0006 table; pinned versions removed as state; Arabic's "outside `SnowballWorkerBase`" removed as class structure |
| 398 | `0006` | row: \| Finnish \| nltk 3.10.3 \| a failed condition ends step 3's search, except on the four genitive spel… | kept | 0006 table; pinned versions removed as state; Arabic's "outside `SnowballWorkerBase`" removed as class structure |
| 399 | `0006` | row: \| French \| snowballstemmer 3.1.1 \| nltk is an older revision with region artefacts; the class is na… | kept | 0006 table; pinned versions removed as state; Arabic's "outside `SnowballWorkerBase`" removed as class structure |
| 400 | `0006` | row: \| German \| nltk 3.10.3 \| no recorded divergence — the default \| — \| | kept | 0006 table; pinned versions removed as state; Arabic's "outside `SnowballWorkerBase`" removed as class structure |
| 401 | `0006` | row: \| Hungarian \| snowballstemmer 3.1.1 \| nltk omits ő, ű and three step 2 suffixes, which is a letter… | kept | 0006 table; pinned versions removed as state; Arabic's "outside `SnowballWorkerBase`" removed as class structure |
| 402 | `0006` | row: \| Italian \| nltk 3.10.3 \| enza/enze become te, not ente — the record that set the rule the others l… | kept | 0006 table; pinned versions removed as state; Arabic's "outside `SnowballWorkerBase`" removed as class structure |
| 403 | `0006` | row: \| Norwegian \| nltk 3.10.3 \| no recorded divergence — Bokmål, nltk's norwegian; Nynorsk is out of sc… | kept | 0006 table; pinned versions removed as state; Arabic's "outside `SnowballWorkerBase`" removed as class structure |
| 404 | `0006` | row: \| Portuguese \| nltk 3.10.3 \| no recorded divergence — the default \| — \| | kept | 0006 table; pinned versions removed as state; Arabic's "outside `SnowballWorkerBase`" removed as class structure |
| 405 | `0006` | row: \| Romanian \| nltk 3.10.3 \| the suffix tables carry the cedilla ş/ţ the description writes, and the… | kept | 0006 table; pinned versions removed as state; Arabic's "outside `SnowballWorkerBase`" removed as class structure |
| 406 | `0006` | row: \| Russian \| nltk 3.10.3 \| the ующая hole in the ending table is reproduced; step 4 runs on Cyrillic… | kept | 0006 table; pinned versions removed as state; Arabic's "outside `SnowballWorkerBase`" removed as class structure |
| 407 | `0006` | row: \| Spanish \| nltk 3.10.3 \| no recorded divergence — the default \| — \| | kept | 0006 table; pinned versions removed as state; Arabic's "outside `SnowballWorkerBase`" removed as class structure |
| 408 | `0006` | row: \| Swedish \| nltk 3.10.3 \| no recorded divergence — the default \| — \| | kept | 0006 table; pinned versions removed as state; Arabic's "outside `SnowballWorkerBase`" removed as class structure |
| 409 | `0006` | Thirteen corpora are frozen from nltk, three from snowballstemmer. | removed: code state | "Thirteen corpora are frozen from nltk, three from snowballstemmer": counts; the rule (no corpus moved for uniformity) is kept |
| 410 | `0006` | The three exceptions are all languages added late; no corpus that began on nltk and agreed with it has been… | removed: code state | "Thirteen corpora are frozen from nltk, three from snowballstemmer": counts; the rule (no corpus moved for uniformity) is kept |
| 411 | `0006` | - tools/requirements.txt pins both references, nltk==3.10.3 and snowballstemmer==3.1.1. | removed: code state | the pins `nltk==3.10.3` and `snowballstemmer==3.1.1`; "pins both references" kept |
| 412 | `0006` | The second is a leaf with no dependencies of its own, so three languages cost the resolved graph one package. | kept | 0006 Consequences |
| 413 | `0006` | - Four stems look wrong read as their own language and are right as parity: esistenza → esistt, pc'er → pc'… | kept | 0006 Consequences |
| 414 | `0006` | So does a Romanian word typed with the modern ș/ț, which matches only the endings without those letters and… | kept | 0006 Consequences |
| 415 | `0006` | - A divergence a corpus cannot carry is pinned by a test instead, because the corpora are compared exactly:… | kept | 0006 Consequences |
| 416 | `0006` | - If a reference ever closes one of these gaps, the corpus drifts and the Oracles are reproducible job repo… | kept | 0006 Consequences |
| 417 | `0006` | The decision is then revisited — the named condition deleted — rather than the corpus quietly regenerated. | kept | 0006 Consequences |
| 418 | `0006` | - The eight records disagree on one number. | kept | 0006 Consequences, restored by the second pass |
| 419 | `0006` | 0086, 0087, 0090, 0091 and 0092 measured against nltk 3.10.1; 0145 and every corpus metadata block name nlt… | kept | 0006 Consequences, the 3.10.1 measurements; "every corpus metadata block names 3.10.3" removed as state |
| 420 | `0006` | The pin moved after the first five were written and no oracle changed, so the measurements stand; 3.10.3 is… | kept | 0006 Consequences; "3.10.3 is the version in force" removed as state |
| 421 | `0007` | Status: accepted · Date: 2026-09-20 | removed: context, no decision | status line |
| 422 | `0007` | Every algorithm here is measured against a Python reference and frozen into tests/oracles/, so parity is th… | kept | 0007 Context |
| 423 | `0007` | Nine records asked the same question one member at a time: | kept | 0007 Context |
| 424 | `0007` | this member does not answer what the reference answers — is that allowed? They answered it nine times, and… | kept | 0007 Context |
| 425 | `0007` | The nine cases fall into three shapes, and the shape is what decides them. | kept | 0007 Context |
| 426 | `0007` | The reference is wrong in a way it does not state. jellyfish 1.2.1 diverges from the published Hamming and… | kept | 0007 Context, the counts replaced by the corpora's own (108 and 136 of 1,522) |
| 427 | `0007` | The same library measures a Match Rating codex by its UTF-8 byte length in three places — the six-character… | folded | 0007 Context, the match rating's byte length as the axis running the other way (#1198) |
| 428 | `0007` | scikit-learn 1.9.0 raises ValueError: math domain error on mutual_info_score([], []), from an unguarded log… | kept | 0007 Context |
| 429 | `0007` | The reference's behaviour is unseeded, or it degrades in silence. sklearn.cluster.KMeans was observed break… | kept | 0007 Context |
| 430 | `0007` | tokenizers 0.23.1 accepts a vocabulary that declares byte_fallback without all 256 &lt;0xXX&gt; pieces and… | kept | 0007 Context |
| 431 | `0007` | difflib.SequenceMatcher applies an autojunk heuristic past 200 elements that is an optimisation of difflib,… | kept | 0007 Context |
| 432 | `0007` | The reference refuses, or answers, where the answer is the caller's guarantee. MAPIE 1.5.0 raises when alph… | kept | 0007 Context |
| 433 | `0007` | 0023 is in this family for the opposite reason, and is kept in the table below because of it: | kept | 0007 Context, the strict decode as a case running the other way |
| 434 | `0007` | BpeTokenizer.Decode used to throw on a byte sequence that is not well-formed UTF-8, w | kept | 0007 Context, the strict decode as a case running the other way |
| 435 | `0007` | Nothing defended the strict decode — it made one-id-at-a-time decoding unusable for any text outside Latin-… | kept | 0007 Context, the strict decode as a case running the other way |
| 436 | `0007` | That is the axis running the other way. | kept | 0007 Context, the strict decode as a case running the other way |
| 437 | `0007` | A divergence from the reference is accepted only when reproducing it would mean reproducing a defect, an un… | kept | 0007 Decision, now under the defining-document rule |
| 438 | `0007` | An accidental byte/character mixup, a tie broken inside a compiled kernel, a silent degradation into a wron… | kept | 0007 Decision; "an accidental byte/character mixup" became "a departure from a definition the document does state" once #1198 followed jellyfish's bytes |
| 439 | `0007` | A rule table, a default, a parameter's presence, an exception type and a lossy decode are not: they are wha… | kept | 0007 Decision |
| 440 | `0007` | Every accepted divergence carries a row in docs/equivalence.md, written in the same commit as the member. T… | kept | 0007 Decision |
| 441 | `0007` | Where the corpus cannot hold the case — because the reference produces no value for it — a named test pins… | kept | 0007 Decision |
| 442 | `0007` | row: \| Hamming.Distance, Jaro.Similarity, [JaroWi | kept | 0007 table, the counts updated |
| 443 | `0007` | row: \| RatcliffObershelp.Similarity \| difflib.SequenceMatcher treats an element occupyin | kept | 0007 table |
| 444 | `0007` | row: \| MutualInformation.Score \| mutual_info_score([], []) raises ValueError: math domai | kept | 0007 table |
| 445 | `0007` | row: \| TokenizerJsonLoader.LoadBpe, BpeVocabulary \| tokenizers 0.23.1 accepts | kept | 0007 table |
| 446 | `0007` | row: \| SplitConformal.Quantile at alpha &lt; 1/(n + 1) \| MAPIE 1.5.0 raises ValueError; | kept | 0007 table |
| 447 | `0007` | row: \| MatchRatingApproach.Codex, MatchRatingApproach.Compare | folded | 0007 table, now *not a divergence* (#1198) |
| 448 | `0007` | row: \| KMeans.Fit on an exact tie \| sklearn.cluster.KMeans(algorithm="lloyd") assigned the second ce | kept | 0007 table |
| 449 | `0007` | row: \| ShapiroWilk.Test, KruskalWallis.Test under [N | folded | 0007 table, rewritten under #1704's rule |
| 450 | `0007` | row: \| BpeTokenizer.Decode \| tokenizers decodes lossily — U+FFFD for a byte sequence tha | kept | 0007 table |
| 451 | `0007` | - Nine rows in docs/equivalence.md carry these cases. | kept | 0007 Consequences, "each case carries a row" |
| 452 | `0007` | Two are incomplete and are corrected in this lot: jaro_winkler_similarity, which states the Winkler paramet… | removed: code state | "Two are incomplete and are corrected in this lot": a past fix; the rule a row states both halves is kept, and the jaro_winkler row now states it |
| 453 | `0007` | - Four cases cannot be frozen, because the reference produces no value to freeze: MAPIE raises where Quanti… | kept | 0007 Consequences |
| 454 | `0007` | They are pinned by SplitConformalEdgeTests, by [InlineData] facts in MatchRatingApproachOracleTests, by loa… | removed: code state | which test classes pin the cases today; "a named test pins it" kept |
| 455 | `0007` | - No frozen case turns on the k-means tie: the two fixtures that hinged on one were replaced with centres t… | kept | 0007 Consequences, as the rule |
| 456 | `0007` | - The oracle corpora are generated from an explicit reference of the published definition wherever the libr… | kept | 0007 Consequences; the helper names removed as state |
| 457 | `0007` | - A change in a reference that closes one of these gaps does not reopen the decision by itself. | kept | 0007 Consequences |
| 458 | `0007` | The divergence was never a bet on the reference staying wrong; it was a refusal to freeze something unreada… | kept | 0007 Consequences |
| 459 | `0007` | What surfaces such a change is the Oracles are reproducible job, and what answers it is a new record. | kept | 0007 Consequences, "a new record" restored by the third pass |
| 460 | `0008` | Status: accepted · Date: 2026-09-25 | removed: context, no decision | status line |
| 461 | `0008` | 0004 records a portable seed as not written: reproducing MT19937 bought parity that an e | folded | 0004 table, the seed and generator rows' reasons |
| 462 | `0008` | Every shuffled splitter followed it, taking the permutation scikit-learn drew rather than the random_state… | folded | 0004 table, the seed and generator rows' reasons |
| 463 | `0008` | train_test_split(stratify=y) ended that equivalence (#1157). | folded | 0004 table, the seed and generator rows' reasons |
| 464 | `0008` | StratifiedShuffleSplit decides how many rows each class sends to each side with _approximate_mode, which br… | folded | 0004 table, the seed and generator rows' reasons |
| 465 | `0008` | No permutation a caller hands in carries that choice, so the input that replaced the seed cannot replay the… | folded | 0004 table, the seed and generator rows' reasons |
| 466 | `0008` | Two .NET packages reproduce numpy.random.RandomState, read on 2026-09-25: | folded | 0004 table and Where each measurement holds |
| 467 | `0008` | RandomState(42).permutation(10) is [8 1 5 0 7 2 9 4 3 6] from numpy 2, from NumSharp 0.70.0 (net8.0 and net… | folded | 0004 table and Where each measurement holds |
| 468 | `0008` | Neither can be a dependency of Lodestar.Preprocessing: a core package carries none (0003) | folded | 0004 table, with decision 0003 |
| 469 | `0008` | numpy's legacy generator is written here, internal to the package that draws from it, and the seed crosses… | folded | 0004, the generator paragraph |
| 470 | `0008` | MT19937 seeded by init_genrand, bounded integers by masked rejection, Fisher-Yates from the top for shuffle… | folded | 0004, the generator paragraph |
| 471 | `0008` | A seed is a long in [0, 2³² − 1], numpy's range, so no generator type is published and nothing goes to Lode… | folded | 0004, the generator paragraph |
| 472 | `0008` | A second package that draws moves it to src/Shared/. | folded | 0004, the generator paragraph |
| 473 | `0008` | This amends 0004's row: | folded | 0004 table, the generator row |
| 474 | `0008` | a portable seed is written here, for the splitters. | folded | 0004 table, the generator row |
| 475 | `0008` | The inputs that replaced a seed stay — a permutation, and the Ω of the sparse decomposition — because a cal… | restored | 0004 generator paragraph, restored with the `order` overloads named (review) |
| 476 | `0008` | - The quiet failure 0004 feared is made loud. A corpus of numpy's raw 32-bit outputs, permutations and choi… | folded | 0004 Consequences, "a generator one bit wrong fails by name" |
| 477 | `0008` | - The two packages above are named where the seed is documented, so the claim that .NET has no copy of nump… | folded | 0004 Consequences, absence claims |
| 478 | `0008` | - Parity now extends to the seed only where the reference's draw is replayed call for call. A reference tha… | folded | 0004 generator paragraph |
| 479 | `0009` | Status: accepted · Date: 2026-09-27 | removed: context, no decision | status line |
| 480 | `0009` | 0005 holds Soundex, NYSIIS, Metaphone and the match rating to jellyfish 1. | removed: context, no decision | what 0005 and 0007 held before #1198, now rewritten in them |
| 481 | `0009` | Metaphone is proven on real words, jellyfish's answers on degenerate letter sequences being its C implement… | removed: context, no decision | what 0005 and 0007 held before #1198, now rewritten in them |
| 482 | `0009` | 0007 records a second boundary as a deliberate divergence: jellyfish measures a match rating codex in UTF-8 | removed: context, no decision | what 0005 and 0007 held before #1198, now rewritten in them |
| 483 | `0009` | The pre-1.0 review of 2026-09-26 found the boundary drawn in the wrong place (#1194, #1195 | folded | 0005 (b) phonetics row's loser (54 of 5,402 real words) and 0007 Context |
| 484 | `0009` | The divergences were not confined to non-words: 54 of 5,402 real ASCII words differed in Metaphone (Fletche… | folded | 0005 (b) phonetics row's loser (54 of 5,402 real words) and 0007 Context |
| 485 | `0009` | The implementation behind jellyfish 1.2.1 is Rust, not C, and its rules are visible in behaviour: a full up… | folded | 0005 (b) phonetics row |
| 486 | `0009` | Soundex, NYSIIS, Metaphone and the match rating reproduce jellyfish 1.2.1 on every input, not on real words… | folded | 0005 (b) phonetics row |
| 487 | `0009` | The match rating measures its codex in UTF-8 bytes, as jellyfish does, and Compare answers null where jelly… | folded | 0005 (b) phonetics row |
| 488 | `0009` | This amends 0005's phonetics row: the Metaphone corpus is no longer the boundary of the claim, and degenera… | folded | 0005 (b) phonetics row |
| 489 | `0009` | It withdraws 0007's match rating row: byte length is no longer a divergence, so Codex("並丝七世") is jellyfish'… | folded | 0007 match rating row, *not a divergence* |
| 490 | `0009` | The rules are reproduced from what jellyfish answers, as 0002 allows, and each is proven by its ora | folded | 0005 (b) phonetics row and 0007's match rating row |
| 491 | `0009` | - Two Unicode facts .NET does not expose are tables in Lodestar.Text: the scalars whose full uppercase diff… | folded | 0005 (b) phonetics row, the two Unicode tables and what lies outside |
| 492 | `0009` | Both were measured over every scalar against jellyfish 1.2.1 and Python's unicodedata 15.0; a scalar Unicod… | folded | 0005 (b) phonetics row, the two Unicode tables and what lies outside |
| 493 | `0009` | - A differential test replaces the real-word boundary: 134,334 inputs — the dictionary and 30,000 random st… | folded | 0005 (b) phonetics row, the differential test; its counts removed as state |
| 494 | `0009` | The corpora gain the names and the non-ASCII cases that used to sit outside the claim. | removed: code state | "The corpora gain the names and the non-ASCII cases": a change to files |
| 495 | `0009` | - Metaphone's corpus, metaphone.json, is no longer special: it stays because its names cover the rules, not… | folded | 0005 (b) phonetics row, `metaphone.json` bounds nothing |
| 496 | `0010` | Status: accepted · Date: 2026-10-17 | removed: context, no decision | status line |
| 497 | `0010` | 0005 proves each family against values frozen from its canonical Python libr | folded | 0007 Context and Decision (the loser: the library as authority on behaviour) |
| 498 | `0010` | Read together, they made the library the authority on behaviour as well as on numbers, its degenerate answe… | folded | 0007 Context and Decision (the loser: the library as authority on behaviour) |
| 499 | `0010` | The Review B after #1702 showed what that costs. | folded | 0007 Context and Decision (the loser: the library as authority on behaviour) |
| 500 | `0010` | Aligning Lodestar.Stats with scipy one test at a time answered NaN for an empty sample in some tests and re… | folded | 0007 Context and Decision (the loser: the library as authority on behaviour) |
| 501 | `0010` | Each algorithm follows the document that defines it — the paper or the published algorithm — and the Python… | folded | 0007 Decision |
| 502 | `0010` | Shapiro-Wilk refuses fewer than three values and a range below 1e-19, and computes past 5000 values, as AS… | folded | 0007 Decision |
| 503 | `0010` | Where the document is silent and the input leaves the statistic undefined — an empty sample, every value ti… | folded | 0007 Decision |
| 504 | `0010` | This amends 0005: a corpus frozen from the library still proves the numbers, and no longer decides a behavi… | folded | 0005 (a), the reach of a corpus |
| 505 | `0010` | It amends 0007's row for Shapiro-Wilk and Kruskal-Wallis under omission: a sample left degenerate answers N… | folded | 0007 table, the Shapiro-Wilk / Kruskal-Wallis / contingency row |
| 506 | `0010` | A divergence from the library is now recorded against the document, in ../equivalence.md, rather than justi… | folded | 0007 Decision, "stated against that document" |
| 507 | `0010` | - Lodestar.Stats applies it first. Kruskal-Wallis on a fully tied pool, the t-tests, Mann-Whitney, Kolmogor… | folded | 0007 Consequences, the rule's reach; the list of members answering NaN removed as state |
| 508 | `0010` | equivalence.md states, row by row, each answer that follows the document rather than the library. | folded | 0007 Decision, a departure stated row by row in equivalence.md |
| 509 | `0010` | - The other packages follow as their reviews reach them. A family whose library departs from its document k… | folded | 0007 Consequences and the MutualInformation row |
| 510 | `0010` | - A degenerate behaviour now needs its document read first. The library's answer is evidence of what the do… | folded | 0005 and 0007 Consequences |
| 511 | `0011` | Status: accepted · Date: 2026-11-19 | removed: context, no decision | status line |
| 512 | `0011` | 0004 records, among its not written rows, three capabilities: | removed: context, no decision | what 0004 held before 2026-11-19, now rewritten in it |
| 513 | `0011` | - the vector autoregression, the one of the four that could be; | removed: context, no decision | what 0004 held before 2026-11-19, now rewritten in it |
| 514 | `0011` | - instrumental variables: 2SLS, LIML and two-step GMM; | removed: context, no decision | what 0004 held before 2026-11-19, now rewritten in it |
| 515 | `0011` | - the panel estimators: PanelOLS, BetweenOLS, FirstDifferenceOLS and RandomEffects. | removed: context, no decision | what 0004 held before 2026-11-19, now rewritten in it |
| 516 | `0011` | Its consequences name these three, among others, as rows a caller reopens. | removed: context, no decision | what 0004 held before 2026-11-19, now rewritten in it |
| 517 | `0011` | All three ship, which here means merged to main, released or not: | removed: context, no decision | when each capability merged and the review that found the record stale (#1219): history |
| 518 | `0011` | - VectorAutoregression.Fit in Lodestar.Stats.TimeSeries landed on 2026-09-16 (#786). | removed: context, no decision | when each capability merged and the review that found the record stale (#1219): history |
| 519 | `0011` | Four days later 0004 carried over the first numbering's 0134, whose decision 3 says of the VAR "It is not w… | removed: context, no decision | when each capability merged and the review that found the record stale (#1219): history |
| 520 | `0011` | - InstrumentalVariables (#1155) and PanelRegression (#1156 | removed: context, no decision | when each capability merged and the review that found the record stale (#1219): history |
| 521 | `0011` | VectorAutoregression's remark said "decision 0004 could write this model", and InstrumentalVariables' cited… | removed: context, no decision | when each capability merged and the review that found the record stale (#1219): history |
| 522 | `0011` | On 2026-09-26 the review of main before 1.0.0 found the record contradicting the code that cites it (#1219 | removed: context, no decision | when each capability merged and the review that found the record stale (#1219): history |
| 523 | `0011` | - A new record amending 0004's rows. Chosen: 0004 keeps the verdicts it carried from 0134's and 0135's read… | removed: context, no decision | the option of a new record, moot once epoch 4 folds it |
| 524 | `0011` | - Rewriting 0004 in place under a raised .numbering-epoch. Epoch 3 did that for 0003's rule. | removed: context, no decision | the option of rewriting 0004 in place, which epoch 4 took on Cyril's decision |
| 525 | `0011` | Loses here: each not written row was true of the day it was read, 0134's and 0135's 2026-09-15, before any… | removed: context, no decision | the option of rewriting 0004 in place, which epoch 4 took on Cyril's decision |
| 526 | `0011` | 0004's restatement of the VAR row on 2026-09-20 was already stale, which this record says rather than rewri… | removed: context, no decision | the option of rewriting 0004 in place, which epoch 4 took on Cyril's decision |
| 527 | `0011` | - Withdrawing the three capabilities. Loses: the vector autoregression is released, in Lodestar.Stats.TimeS… | folded | 0004, the losers for the three rows, restored from 5542ac69's wording: the VAR released in 0.1.0, IV and panel kept on #689's v1 scope (review, eighth pass) |
| 528 | `0011` | They are kept because #1155 and #1156 were opened to close their no counterpart yet rows of docs/equivalenc… | folded | 0004, the losers for the three rows, restored from 5542ac69's wording: the VAR released in 0.1.0, IV and panel kept on #689's v1 scope (review, eighth pass) |
| 529 | `0011` | The three rows read written here, each on the measurement 0004 gave it. These three verdicts are this recor… | folded | 0004, the three rows and the dates of their readings |
| 530 | `0011` | Each why is quoted from 0004's row, and rests on the reading the first numbering's 0134 and 0135 took on 20… | folded | 0004, the three rows and the dates of their readings |
| 531 | `0011` | The absence of a .NET incumbent is not re-read here. | folded | 0004, the three rows and the dates of their readings |
| 532 | `0011` | row: \| vector autoregression \| written here, in Lodestar.Stats.TimeSeries \| VAR(...).fit(p) is equation-… | folded | 0004 table |
| 533 | `0011` | row: \| instrumental variables — 2SLS, LIML, two-step GMM \| written here, in Lodestar.Stats.Regression \|… | folded | 0004 table |
| 534 | `0011` | row: \| panel estimators — PanelOLS, BetweenOLS, FirstDifferenceOLS, RandomEffects \| written here, in Lode… | folded | 0004 table |
| 535 | `0011` | This amends, in 0004, for these three rows only: | folded | 0004 table |
| 536 | `0011` | - the rows themselves; | folded | 0004 table |
| 537 | `0011` | - its method's "Every verdict below was taken between 2026-08-30 and 2026-09-16": these three are this reco… | folded | 0004 method step 5 and the rows' dates |
| 538 | `0011` | - the consequence that a caller reopens them, which no longer applies, since they are not not written; | folded | 0004 Consequences: the three are no longer *not written* |
| 539 | `0011` | - 0004's third question, is there a caller?, under which "a void that is real, provable and unclaimed is re… | folded | 0004 caller question: the #689 scope as their claim |
| 540 | `0011` | None names a caller; each was opened instead as an issue of Cyril's, as the next paragraph records, and the… | folded | 0004 caller question: the #689 scope as their claim |
| 541 | `0011` | What 0004 says of any other row, and whether a lot like these may claim another void, is untouched. | folded | 0004 caller question: "whether another lot may claim a void the same way is not decided here" |
| 542 | `0011` | How the three were opened: in the first numbering, 0134 left the vector autoregression to "a new issue" "if… | folded | 0004 caller question, near verbatim: #786 rests on 0134's finding, #1155 and #1156 on #689's v1 scope (review, eighth pass) |
| 543 | `0011` | Cyril opened each: #786, which rests on 0134's finding that the model could be written, and, ten days after… | folded | 0004 caller question, near verbatim: #786 rests on 0134's finding, #1155 and #1156 on #689's v1 scope (review, eighth pass) |
| 544 | `0011` | - A citation of 0004 for one of these three verdicts reads this record too. The vector autoregression's, th… | removed: context, no decision | citing 0004 together with 0011, moot once 0011 is folded |
| 545 | `0011` | A citation of 0004 for a measurement or for an absence it records stays a citation of 0004 alone. | removed: context, no decision | citing 0004 together with 0011, moot once 0011 is folded |

### Added: claims the new records carry that the old ones did not

| record | added claim | source |
| --- | --- | --- |
| all seven | A bare four-digit number names a first-numbering record; a record of this numbering is cited as a linked *decision NNNN* | review, first pass |
| all seven | Dated 2026-12-03, the date of the text | Cyril's scope (epoch 4) |
| `0001` | The losers: `net8.0` alone, and a reduced `netstandard2.0` surface | Cyril's scope: each record keeps its options and its loser |
| `0001` | A package reaches its siblings by `ProjectReference` until the packages are on nuget.org; `dotnet pack` emits the declared version; the published-floor model returns after the first publication | #1739 |
| `0001` | The core packages carry no external dependency on `net10.0` | review, fifth pass (the old text said "the `net10.0` packages") |
| `0001` | `ArtifactLoadOptions` stays in its package under decision 0003 (e) because it reaches its package's internal limits | review, sixth pass |
| `0002` | The three options: read any reference, read permissive ones for behaviour, read none | Cyril's scope: options and loser |
| `0002` | `linearmodels`, NCSA, admitted by this rule (#1155) | the reference #1155 and #1156 freeze from, read from its wheel |
| `0002` | A new pin is read again; the notices carry the wheel's whole licence expression | the first rewrite, from the removed Context findings |
| `0003` | The `.csproj` reference follows decision 0001: `ProjectReference` until the first publication | #1739 |
| `0003` | The exchange rule named as epoch 2's loser in (e) | Cyril's scope: options and loser |
| `0003` | `net10.0` alone loses for ILGPU because it drops runtimes the dependency serves | `0101`/`0103`, stated as the loser |
| `0004` | A verdict is a decision: *written here*, *delegated*, *not written* until its reopening condition | Cyril's scope: a record states "we decide that" |
| `0004` | The VAR rests on `0134`'s finding through #786; IV and panel's claim on the void is #689's v1 scope through #1155 and #1156; whether another lot may claim a void so is not decided | `0011`, folded |
| `0004` | The seed row's condition (a caller asking `random_state` on the decomposition); `MiniBatchKMeans`' (a caller, through the replayed generator); iterated GMM *void recorded*, a caller | review, second pass, from `0072`, `0131` and `0135` |
| `0004` | MinHash, SimHash and the banded LSH index *written here* (#602, 2026-09-10), with the incumbents named | review, third pass, from #602's commit `b860290a` |
| `0004` | The *from* column's issue numbers name the reading or work that decided a row, on its date | review, sixth pass |
| `0004` | The losers for the generator row (NumSharp/NumpyDotNet, only a permutation, a generator type) and for the three rows (keep *not written*, withdraw) | `0008` and `0011`, folded; Cyril's scope: options and loser |
| `0005` | A corpus proves the numbers and decides behaviour only where the library implements the defining document | `0010`, folded (#1704) |
| `0005` | A 2x bar against the Unigram encoder loses | the first rewrite, from the removed `BpeBenchmarks` sentence |
| `0005` | A version is read from the lock; a measurement names its version | the first rewrite, from the removed version figures |
| `0006` | A corpus that agrees with `nltk` is not moved to `snowballstemmer` for uniformity | the first rewrite, from the removed corpus counts |
| `0007` | Where the document is silent and the library answers, the library's answer is the behaviour: the phonetic encoders follow jellyfish | `0009` and `0010` read together, Cyril's scope (fold both) |
| `0007` | Treating the library as the authority on behaviour loses | `0010`'s Context, stated as the loser |
| `0007` | The rule reaches `Lodestar.Stats` first and each package as its review reaches it; the empty labelling's `0.0` waits for `Lodestar.Metrics`' review | `0010`'s Consequences, reviews five and six |
| `0007` | The corpora's divergence counts, 108 and 136 of 1,522 | review, third pass, read from the corpora |
