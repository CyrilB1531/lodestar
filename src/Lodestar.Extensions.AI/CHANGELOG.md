# Changelog — Lodestar.Extensions.AI

What changed in `Lodestar.Extensions.AI`, one release at a time and newest first. Each entry is one
sentence, the issue and the commit, as [`CONTRIBUTING.md`](https://github.com/CyrilB1531/lodestar/blob/main/CONTRIBUTING.md#definition-of-done)'s item 7 sets out.

## [Unreleased]

### Changed

- `Microsoft.Extensions.AI.Abstractions` moves from 10.10.0 to 11.0.1. ([#1875](https://github.com/CyrilB1531/lodestar/issues/1875))
- The `Lodestar.Onnx` dependency floor rises from 0.1.0 to 0.1.2 and the `Lodestar.Embeddings` one from 0.8.0 to 0.8.1, for the truncation `GenerateAsync` inherits. ([#1257](https://github.com/CyrilB1531/lodestar/issues/1257))
- The `Lodestar.Embeddings` dependency floor rises from 0.6.0 to 0.8.0, the release that forwards its data types to `Lodestar.Abstractions`. ([#1142](https://github.com/CyrilB1531/lodestar/issues/1142))

### Fixed

- `OnnxEmbeddingGenerator.GenerateAsync` faults, an empty input included, on the configuration fields sentence-transformers refuses at load, where it read them past, and on a `processing_kwargs` Python cannot take as a set, where it faulted only at the first text; a length that loads and fails each encode now faults only at the first text, so an empty input with it no longer faults, as `OnnxTextEmbedder.EmbedBatch` does. ([#1794](https://github.com/CyrilB1531/lodestar/issues/1794), [#1795](https://github.com/CyrilB1531/lodestar/issues/1795), [#1796](https://github.com/CyrilB1531/lodestar/issues/1796))
- `OnnxEmbeddingGenerator.GenerateAsync` refuses a text past the model's limit, naming `encoder`, under a configured `only_second` handed no length, which cuts no text, where it cut the text at that limit, and its page says so. ([#1793](https://github.com/CyrilB1531/lodestar/issues/1793))
- The `OnnxEmbeddingGenerator.GenerateAsync` page says a text past the model's limit stays refused where the configured length is below the template, where it said every such text is cut. ([#1780](https://github.com/CyrilB1531/lodestar/issues/1780))
- `OnnxEmbeddingGenerator.GenerateAsync` truncates a text to the model's configured `max_seq_length`, else 256, when its encoder sets no `MaxLength`, where it refused a text past the model's limit, and lowercases it where the configuration's `do_lower_case` is true. ([#1257](https://github.com/CyrilB1531/lodestar/issues/1257))
- `OnnxEmbeddingGenerator.GenerateAsync` returns every failure in a faulted or cancelled task, as Microsoft.Extensions.AI's own generators do, where it threw from the call. ([#1214](https://github.com/CyrilB1531/lodestar/issues/1214))
- Each `Embedding<float>` `OnnxEmbeddingGenerator` returns carries the generator's `ModelId` and a `CreatedAt` timestamp, where both were null. ([#1214](https://github.com/CyrilB1531/lodestar/issues/1214))
- `OnnxEmbeddingGenerator.GenerateAsync` faults with a refused text under `values`, and `Dispose` says a later call faults its task rather than throwing. ([#1345](https://github.com/CyrilB1531/lodestar/issues/1345), [#1346](https://github.com/CyrilB1531/lodestar/issues/1346))

## [0.1.1] — 2026-09-24

### Changed

- `Microsoft.Extensions.AI.Abstractions` moves from 10.9.0 to 10.10.0. ([#622](https://github.com/CyrilB1531/lodestar/issues/622), [`8603bb01`](https://github.com/CyrilB1531/lodestar/commit/8603bb01))
- The `Lodestar.Embeddings` dependency floor rises from 0.5.0 to 0.6.0. ([#682](https://github.com/CyrilB1531/lodestar/issues/682), [`afc1909d`](https://github.com/CyrilB1531/lodestar/commit/afc1909d))

### Fixed

- The generation reference page places the package in the interop tier, per decision 0089, where it called it a satellite. ([#949](https://github.com/CyrilB1531/lodestar/issues/949))

## [0.1.0] — 2026-09-10

### Added

- **`Lodestar.Extensions.AI` 0.1.0 — the ONNX embedding path, behind `Microsoft.Extensions.AI`'s own interface.** `OnnxEmbeddingGenerator` implements `IEmbeddingGenerator<string, Embedding<float>>` over an `OnnxTextEmbedder` and a `BatchEncoder`, so a Semantic Kernel pipeline or any `Microsoft.Extensions.AI` chain can hold Lodestar embeddings without knowing Lodestar. It adds **no arithmetic**: every vector is what `OnnxTextEmbedder.EmbedBatch` returned for that text, which is why the suite asserts identity with that overload exactly rather than within a tolerance, and why this package carries no oracle corpus of its own. It is the **second satellite**, and it exists rather than being a second dependency on `Lodestar.Onnx` because [decision 0076](https://github.com/CyrilB1531/lodestar/blob/53af23c2/docs/decisions/0076-a-core-package-carries-no-external-dependency.md) says an external dependency earns its own package named for it — so a caller who wants inference and not the AI abstractions still restores nothing extra. Three things are stated rather than left to be discovered: the returned task is **already completed**, since the model runs in the calling process and `Task.Run` would move the same CPU without telling the caller anything true; `EmbeddingGenerationOptions.Dimensions` is **checked, not honoured**, because an ONNX model's width is fixed at export, and a width the model provably does not produce is refused instead of silently ignored; and the generator **takes ownership** of the embedder, because `IEmbeddingGenerator` is `IDisposable` and a consumer holding it through the interface cannot see that disposing would otherwise leave a native session open. `GetService` answers for the metadata, for the generator itself, and for the underlying `OnnxTextEmbedder` — the only way to reach the single-sequence entry point through an interface that has no shape for it. ([#570](https://github.com/CyrilB1531/lodestar/issues/570))
