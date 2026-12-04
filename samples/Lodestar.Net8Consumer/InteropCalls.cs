using System.Text.Json;
using Lodestar.Embeddings.Tokenization;
using Lodestar.Extensions.AI;
using Lodestar.Extensions.VectorData;
using Lodestar.Onnx;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.VectorData;

namespace Lodestar.Net8Consumer;

/// <summary>
/// Extensions.AI, and with it Onnx and Embeddings, and Extensions.VectorData, each driven through
/// the path that loads its foreign dependency.
/// </summary>
internal static class InteropCalls
{
    private static readonly string[] Texts = ["the cat sat", "a dog ran"];
    private static readonly string[] Keywords = ["elephant", "zebra"];
    private static readonly float[] AxisX = [1f, 0f, 0f];
    private static readonly float[] AxisY = [0f, 1f, 0f];
    private static readonly float[] AxisZ = [0f, 0f, 1f];

    /// <summary>The width of the first vector, or -1 when the batch came back short.</summary>
    public static async Task<int> EmbedAsync()
    {
        string corpusPath = Path.Combine(AppContext.BaseDirectory, "batch_encoding.json");
        using JsonDocument corpus = JsonDocument.Parse(await File.ReadAllTextAsync(corpusPath).ConfigureAwait(false));
        JsonElement metadata = corpus.RootElement.GetProperty("metadata");
        var vocabulary = metadata.GetProperty("vocab").EnumerateObject()
            .ToDictionary(entry => entry.Name, entry => entry.Value.GetInt32(), StringComparer.Ordinal);
        var tokenizer = new WordPieceTokenizer(vocabulary, metadata.GetProperty("unk_token").GetString()!);

        // The generator owns the embedder and disposes it too; a second Dispose is safe by contract.
        using var embedder = new OnnxTextEmbedder(Path.Combine(AppContext.BaseDirectory, "tiny_embedder.onnx"), tokenizer);
        using var generator = new OnnxEmbeddingGenerator(embedder, new BatchEncoder(tokenizer));
        GeneratedEmbeddings<Embedding<float>> vectors = await generator.GenerateAsync(Texts).ConfigureAwait(false);
        return vectors.Count == Texts.Length ? vectors[0].Dimensions : -1;
    }

    /// <summary>The keys a hybrid search of two, then a vector search of one, return in order.</summary>
    public static async Task<string> SearchAsync()
    {
        using var notes = new LodestarVectorStoreCollection<string, Note>("notes");
        await notes.UpsertAsync([
            new Note { Id = "a", Text = "the cat sat on the mat", Embedding = AxisX },
            new Note { Id = "b", Text = "the dog ran in the park", Embedding = AxisY },
            new Note { Id = "c", Text = "an elephant crossed the river", Embedding = AxisZ },
        ]).ConfigureAwait(false);

        var ids = new List<string>();
        await foreach (VectorSearchResult<Note> hit in notes.HybridSearchAsync(AxisX, Keywords, 2).ConfigureAwait(false))
        {
            ids.Add(hit.Record.Id);
        }

        await foreach (VectorSearchResult<Note> hit in notes.SearchAsync(AxisY, 1).ConfigureAwait(false))
        {
            ids.Add(hit.Record.Id);
        }

        return string.Join(",", ids);
    }
}

/// <summary>A key, a full-text property and a three-wide vector: enough for both halves of a hybrid search.</summary>
internal sealed class Note
{
    [VectorStoreKey]
    public string Id { get; set; } = string.Empty;

    [VectorStoreData(IsFullTextIndexed = true)]
    public string Text { get; set; } = string.Empty;

    [VectorStoreVector(3)]
    public ReadOnlyMemory<float> Embedding { get; set; }
}
