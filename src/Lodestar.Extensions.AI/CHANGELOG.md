# Changelog — Lodestar.Extensions.AI

What changed in `Lodestar.Extensions.AI`, one release at a time and newest first. Each entry is one
sentence, the issue and the commit, as [`CONTRIBUTING.md`](https://github.com/CyrilB1531/lodestar/blob/main/CONTRIBUTING.md#definition-of-done)'s item 7 sets out.

Everything before 1.0.0 is in [this file as it stood before the release](https://github.com/CyrilB1531/lodestar/blob/cf480848/src/Lodestar.Extensions.AI/CHANGELOG.md), the [release tags](https://github.com/CyrilB1531/lodestar/tags) and the [closed issues](https://github.com/CyrilB1531/lodestar/issues?q=is%3Aissue+is%3Aclosed+label%3ALodestar.Extensions.AI).

## [Unreleased]

### Changed

- `Microsoft.Extensions.AI.Abstractions` moves from 11.0.1 to 11.1.0. ([#1904](https://github.com/CyrilB1531/lodestar/issues/1904))
- The `Lodestar.Embeddings` floor is 1.0.1, the release past GHSA-jhxf-6qff-p2jg. ([#1908](https://github.com/CyrilB1531/lodestar/issues/1908))

## [1.0.0] — 2026-12-04

### Changed

- `Microsoft.Extensions.AI.Abstractions` moves from 10.10.0 to 11.0.1. ([#1875](https://github.com/CyrilB1531/lodestar/issues/1875))
- The `Lodestar.*` dependencies' floor is 1.0.0. ([#1109](https://github.com/CyrilB1531/lodestar/issues/1109))

### Fixed

- `OnnxEmbeddingGenerator.GenerateAsync` faults, an empty input included, on the configuration fields sentence-transformers refuses at load, where it read them past, and on a `processing_kwargs` Python cannot take as a set, where it faulted only at the first text; a length that loads and fails each encode now faults only at the first text, so an empty input with it no longer faults, as `OnnxTextEmbedder.EmbedBatch` does. ([#1794](https://github.com/CyrilB1531/lodestar/issues/1794), [#1795](https://github.com/CyrilB1531/lodestar/issues/1795), [#1796](https://github.com/CyrilB1531/lodestar/issues/1796))
- `OnnxEmbeddingGenerator.GenerateAsync` refuses a text past the model's limit, naming `encoder`, under a configured `only_second` handed no length, which cuts no text, where it cut the text at that limit, and its page says so. ([#1793](https://github.com/CyrilB1531/lodestar/issues/1793))
- The `OnnxEmbeddingGenerator.GenerateAsync` page says a text past the model's limit stays refused where the configured length is below the template, where it said every such text is cut. ([#1780](https://github.com/CyrilB1531/lodestar/issues/1780))
- `OnnxEmbeddingGenerator.GenerateAsync` truncates a text to the model's configured `max_seq_length`, else 256, when its encoder sets no `MaxLength`, where it refused a text past the model's limit, and lowercases it where the configuration's `do_lower_case` is true. ([#1257](https://github.com/CyrilB1531/lodestar/issues/1257))
- `OnnxEmbeddingGenerator.GenerateAsync` returns every failure in a faulted or cancelled task, as Microsoft.Extensions.AI's own generators do, where it threw from the call. ([#1214](https://github.com/CyrilB1531/lodestar/issues/1214))
- Each `Embedding<float>` `OnnxEmbeddingGenerator` returns carries the generator's `ModelId` and a `CreatedAt` timestamp, where both were null. ([#1214](https://github.com/CyrilB1531/lodestar/issues/1214))
- `OnnxEmbeddingGenerator.GenerateAsync` faults with a refused text under `values`, and `Dispose` says a later call faults its task rather than throwing. ([#1345](https://github.com/CyrilB1531/lodestar/issues/1345), [#1346](https://github.com/CyrilB1531/lodestar/issues/1346))
