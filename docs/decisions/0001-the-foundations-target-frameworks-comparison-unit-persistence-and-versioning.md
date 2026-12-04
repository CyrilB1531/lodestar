---
status: accepted
supersedes: []
amends: []
applies: []
---
# 0001 — The foundations: target frameworks, comparison unit, persistence and versioning

**Status:** accepted · **Date:** 2026-12-03

## Context

Four choices are made once and every package is written under them: what a library compiles
against, what a character-based algorithm counts as one character, what a fitted model looks like
on disk, and what a version number is a statement about. They come from the first numbering's
`0001`, `0002`, `0011`, `0012` and `0055`. A bare four-digit number names a record of the first numbering, which reads at
`git show 53af23c2:docs/decisions/`; a record of this numbering is always cited as a linked
*decision NNNN*.

Each was a choice between live options. `net8.0` (LTS) was the brief's suggestion and
`netstandard2.0` was declined once before being taken. The comparison unit could have been the
UTF-16 unit, the code point or the grapheme cluster. Persistence could have been `BinaryFormatter`,
a third-party serializer or a hand-written reader, and versioning could have been one
repository-wide `<Version>` or a number derived from git by a version tool.

## Decision

**Every package multi-targets `net10.0` and `netstandard2.0`, and the two builds expose the same
public API** (`0001`). `netstandard2.0` reaches equivalent behaviour through conditional
compilation, never a reduced surface; it widens reach to .NET Framework 4.6.1+, Mono, Xamarin and
Unity, which matters because a package on nuget.org has no identified consumer by definition.
Gaps are closed in a fixed order: PolySharp compile-time polyfills, then `System.Memory` and
`System.Numerics.Vectors` referenced only on that target, then a hand-written fallback in
`src/Shared/` compiled into every library under `Lodestar.Internal`, so no call site carries an
`#if`. Executables — tests, benchmarks — stay on `net10.0`: `netstandard2.0` is a contract, not a
runtime. A package whose one dependency publishes no `netstandard2.0` asset takes the lowest
standard that dependency does publish, and no lower framework is offered in its place
([decision 0003](0003-the-package-layout-tiers-boundaries-and-edges.md) (b)).

The one deliberate behavioural split is
[`VectorMath.Dot`](../reference/embeddings/search/vectormath-dot.md), `Vector<T>` on net10 and a
scalar loop below it; `R2` and `ExplainedVariance` add a lane-wise Neumaier sum whose two targets
are **not** guaranteed bit-identical, which is narrower than the bit-identity
[`Pooler.MeanPoolBatch`](../reference/embeddings/pooling/pooler-meanpoolbatch.md) asserts.

- **The losers.** `net8.0` alone loses the .NET Framework, Mono, Xamarin and Unity callers
  `netstandard2.0` reaches; a reduced `netstandard2.0` surface would make one package two
  contracts.

**The comparison unit is the UTF-16 code unit by default, and the code point on request**
(`0002`). A Python `str` iterates code points and a .NET `string` iterates UTF-16 code units, so a
character outside the Basic Multilingual Plane occupies two positions here and one there — the
single largest source of divergence from the reference libraries. `TextElement.Utf16Unit` is `0`
and therefore the default: allocation-free, and in agreement with Python for all BMP text.
`TextElement.CodePoint` is offered on every affected algorithm and costs one pooled decode pass
per operand; it is the mode the oracle corpora are generated under and replayed with, because the
references work on code points. Grapheme clusters are deferred — they need
segmentation, they allocate, and no targeted Python library offers an oracle for them. Lone
surrogates are preserved at their unit value, like a Python `str`, rather than throwing.

**A persisted artifact is one versioned JSON document, written and read with `System.Text.Json`**
(`0011`). A loaded file is untrusted input, so `BinaryFormatter` and polymorphic deserialization
are out, and so is the `pickle.load` habit these APIs mirror. `System.Text.Json` is the **single
deliberate exception to the no-external-dependency rule**: in-box from `net8.0`, and taken as a
package on `netstandard2.0` alone, declared by `Lodestar.Text` and `Lodestar.Embeddings` — the two
packages that ship artifacts — and by no other. `tools/check_nuspec_dependencies.py` asserts
exactly that per target framework, and `THIRD-PARTY-NOTICES.md` records it. What the exception
buys is not a dependency avoided but a hand-written JSON parser with a security boundary running
through it; the minimal protobuf reader in `SentencePieceModelLoader` is the counter-example that
shows the line is real, four wire types against a frozen format with no in-box alternative at
all.

The contract the format carries:

| element | rule |
| --- | --- |
| header | `$schema` names the artifact kind and `version` is numbered per artifact |
| unknown properties | rejected, naming the property — ignoring them loads a model nobody saved |
| a single double | shortest round-trippable form on net10, invariant `"G17"` on `netstandard2.0` |
| non-finite values | refused on write, and refused again on read of the raw-bits block |
| the idf vector | one base64 string of little-endian IEEE-754 bits, decoded by the same library |
| the vocabulary | stays a plain JSON array of strings: it is what a person reads |
| escaping | `JavaScriptEncoder.UnsafeRelaxedJsonEscaping`, since accented tokens are the ordinary case |
| bounds | vocabulary 1 000 000, token 1024 chars, JSON depth 32, 256 MiB total, array 1 000 000 |
| API | `Save(Stream)`, `Save(string)`, static `Load(…, ArtifactLoadOptions?)`, async counterparts |

Every count read from a file sizes a buffer, so every count is checked before use and exceeding a
limit is `InvalidDataException` naming both the limit and the value. A stream passed in is never
disposed; the `path` overloads own the `FileStream` they open. **The `$schema` string is part of
the contract**: its `datanet/<artifact>` prefix, from the project's former name, is kept, because
changing it stops every file already written from loading.

**The artifact gets a binary sidecar only once a block can be ingested whole, and that condition
is the decision** (`0055`). Measured on the persistence corpus, 10 000 × 384 with ids: the `.npy`
block plus head is 15 469 135 bytes against the artifact's 20 589 007, **1.331× smaller**, and
[`EmbeddingIndex.Load`](../reference/embeddings/search/embeddingindex-load.md) at 11.834 ms against
a sidecar floor of 5.847 ms is **2.02×**, because the cost is the JSON scan around the block and
not the base64. But rebuilding the index vector by vector cost 17.973 ms, **slower than the
artifact it would replace**, so the order is fixed: bulk ingest first, sidecar second, and the head
stays JSON and stays the artifact's own.

**Each publishable package declares its own version in a sibling `Version.props`, and that number
is a deliberate statement about its public API** (`0012`). A repository-wide `<Version>`
republished packages at a number describing no change in them. The file holds a *named* property,
`LodestarTextVersion` and its siblings, because the project's own identity, a sibling's dependency
range and the version `samples/` packs all need the number. A declared version never equals one
already on the feed, and `tools/check_version_floor.py` enforces that. Tags are
`<PackageId>/v<Version>`; the tag says which declared version to release and never sets it. A
version tool — MinVer, Nerdbank.GitVersioning, GitVersion — loses because all three derive a number
from git topology.

**Until the packages are on nuget.org, a package reaches its `Lodestar.*` siblings by
`ProjectReference`** ([#1739](https://github.com/CyrilB1531/lodestar/issues/1739)), and
`dotnet pack` turns each reference into a dependency on the sibling's declared version, the range
`tools/check_nuspec_dependencies.py` asserts. A change to two packages is then one branch tested
against both working trees. The published-floor model — a `PackageReference` on a version already
on the feed, raised as a semver decision — is what that first publication returns to, in a change
of its own.

## Consequences

- **Both builds are executed, not merely compiled.** The `*.NetStandard.Tests` mirrors link the
  same test sources and pin `SetTargetFramework=netstandard2.0`, so a new test file is picked up by
  both automatically. `SetTargetFramework` does not cross a `PackageReference` — NuGet resolves
  package assets against the mirror's own framework — so a mirror pins every `Lodestar.*`
  dependency, transitive ones included, with its own `ProjectReference`, and
  `NetStandardAssemblyGuardTests` asserts one fact per assembly it must prove it loaded.
- **The core packages carry no external dependency on `net10.0`**, and the `netstandard2.0`
  qualifier is stated wherever that claim is made.
- **The sample judges the packed packages only under an isolated `NUGET_PACKAGES`**, because the
  global packages folder is consulted ahead of every source and would otherwise serve the released
  assembly while appearing to validate the working tree.
- **`ArtifactLoadOptions` is declared once per package**, in `Lodestar.Text.Persistence` and
  `Lodestar.Embeddings.Persistence`, rather than shared. One public type in two assemblies is an
  ambiguous reference for anyone consuming both, and a type that reaches its package's internal
  limits stays in its package under
  [decision 0003](0003-the-package-layout-tiers-boundaries-and-edges.md) (e). The reading helpers
  behind it are shared, as `internal` types in `Lodestar.Internal.Persistence` under
  `src/Shared/Persistence/`.
