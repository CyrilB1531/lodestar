# Lodestar.Extensions.VectorData

[![Lodestar.Extensions.VectorData on NuGet](https://img.shields.io/nuget/v/Lodestar.Extensions.VectorData?label=NuGet&color=004880)](https://www.nuget.org/packages/Lodestar.Extensions.VectorData)

An in-process `Microsoft.Extensions.VectorData` store: collections of records with
vector search ranked as Lodestar's `EmbeddingIndex` ranks, keyword search scored as its `Bm25Index`
scores, and hybrid search fusing the two by reciprocal rank, each kept current one written record at
a time. Nothing to deploy: the store lives in the process that uses
it.

`Note` is any record class carrying a key, a text and a vector property.

## Install

```bash
dotnet add package Lodestar.Extensions.VectorData
```

## Example

```csharp
using Lodestar.Extensions.VectorData;
using Microsoft.Extensions.VectorData;

static async Task<string> FuseAsync()
{
    using var notes = new LodestarVectorStoreCollection<string, Note>("notes");
    await notes.UpsertAsync([
        new Note { Id = "a", Text = "the cat sat on the mat", Embedding = new float[] { 1f, 0f, 0f } },
        new Note { Id = "b", Text = "the dog ran in the park", Embedding = new float[] { 0f, 1f, 0f } },
        new Note { Id = "c", Text = "an elephant crossed the river", Embedding = new float[] { 0f, 0f, 1f } },
    ]);

    List<VectorSearchResult<Note>> hits = await notes
        .HybridSearchAsync(new float[] { 1f, 0f, 0f }, ["elephant", "zebra"], 2)
        .ToListAsync();
    return string.Join(",", hits.Select(hit => hit.Record.Id));   // c,a
}
```

## Parity

Its search sits on `Lodestar.Embeddings` and `Lodestar.Text`, which carry the parity;
the store follows the `Microsoft.Extensions.VectorData` contracts.
[`docs/equivalence.md`](https://github.com/CyrilB1531/lodestar/blob/main/docs/equivalence.md) maps each Python call to its C#
counterpart, with every deliberate divergence.

## Dependencies

An interop package ([decision 0003](https://github.com/CyrilB1531/lodestar/blob/main/docs/decisions/0003-the-package-layout-tiers-boundaries-and-edges.md)),
built for `net10.0` and `netstandard2.0`:

- `Lodestar.Embeddings` 1.0.0 or later
- `Lodestar.Text` 1.0.0 or later
- `Microsoft.Extensions.VectorData.Abstractions` 11.0.1 or later
- `Microsoft.Bcl.AsyncInterfaces` 11.0.0 or later, on `netstandard2.0` only
- `System.Memory` 4.6.3 or later, on `netstandard2.0` only
- `System.Numerics.Vectors` 4.6.1 or later, on `netstandard2.0` only

A netcoreapp2.0 to net9.0 app, or a .NET Framework 4.6.1 one, receives the `netstandard2.0` build,
and with it `Microsoft.Bcl.AsyncInterfaces` 11.0.0, whose build warns that it does not support that
target.
The warning carries no code, so `NoWarn` cannot name it. It fails a build that treats MSBuild
warnings as errors — `-warnaserror` or `MSBuildTreatWarningsAsErrors`; the `TreatWarningsAsErrors`
property alone leaves it a warning — unless the app sets
`<SuppressTfmSupportBuildWarnings>true</SuppressTfmSupportBuildWarnings>`.
It is accepted rather than worked around: net8.0 and net9.0 left support in November 2026, and
the other targets earlier.

## Documentation

- Reference: [extensions-vectordata/store](https://github.com/CyrilB1531/lodestar/blob/main/docs/reference/extensions-vectordata/store.md)
- [Changelog](https://github.com/CyrilB1531/lodestar/blob/main/src/Lodestar.Extensions.VectorData/CHANGELOG.md)
- [Performance](https://github.com/CyrilB1531/lodestar/blob/main/src/Lodestar.Extensions.VectorData/performance.md)
- [All packages](https://github.com/CyrilB1531/lodestar/blob/main/README.md)
