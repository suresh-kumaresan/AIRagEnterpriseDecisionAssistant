using AIRagEnterpriseDecisionAssistant.Domain.Entities;
using AIRagEnterpriseDecisionAssistant.Domain.Interfaces;
using Microsoft.Extensions.Options;
using Qdrant.Client;
using Qdrant.Client.Grpc;

namespace AIRagEnterpriseDecisionAssistant.Infrastructure.VectorStore;

public sealed class QdrantVectorStore : IVectorStore
{
    private readonly QdrantClient _client;
    private readonly QdrantOptions _options;

    public QdrantVectorStore(
        QdrantClient client,
        IOptions<QdrantOptions> options)
    {
        _client = client;
        _options = options.Value;
    }

    public async Task UpsertAsync(
        IReadOnlyList<DocumentChunk> chunks,
        CancellationToken cancellationToken = default)
    {
        if (chunks is null || chunks.Count == 0)
        {
            return;
        }

        var vectorSize = chunks[0].Embedding.Length;

        if (vectorSize == 0)
        {
            throw new InvalidOperationException(
                "Document chunk contains an empty embedding.");
        }

        await EnsureCollectionAsync(vectorSize);

        var points = chunks.Select(chunk => new PointStruct
        {
            Id = new PointId
            {
                Uuid = chunk.Id.ToString()
            },

            Vectors = new Vectors
            {
                Vector = new Vector
                {
                    Data = { chunk.Embedding }
                }
            },

            Payload =
            {
                ["documentId"] = chunk.DocumentId.ToString(),
                ["chunkIndex"] = chunk.ChunkIndex,
                ["content"] = chunk.Content,
                ["sourceReference"] = chunk.SourceReference,
                ["tokenCount"] = chunk.TokenCount
            }
        }).ToList();

        await _client.UpsertAsync(
            collectionName: _options.CollectionName,
            points: points,
            cancellationToken: cancellationToken);
    }

    public async Task<IReadOnlyList<DocumentChunk>> SearchAsync(
        float[] embedding,
        int topK = 5,
        CancellationToken cancellationToken = default)
    {
        if (embedding is null || embedding.Length == 0)
        {
            throw new ArgumentException(
                "Embedding cannot be empty.",
                nameof(embedding));
        }

        if (topK <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(topK));
        }

        var result = await _client.SearchAsync( collectionName: _options.CollectionName, vector: embedding, limit: (ulong)topK, cancellationToken: cancellationToken);

        return result
            .Select(point => new DocumentChunk
            {
                Id = Guid.Parse(point.Id.Uuid),

                DocumentId = Guid.Parse(
                    point.Payload["documentId"].StringValue),

                ChunkIndex = (int)
                    point.Payload["chunkIndex"].IntegerValue,

                Content =
                    point.Payload["content"].StringValue,

                SourceReference =
                    point.Payload["sourceReference"].StringValue,

                TokenCount = (int)
                    point.Payload["tokenCount"].IntegerValue
            })
            .ToList();
    }

    private async Task EnsureCollectionAsync(int vectorSize)
    {
        var collections = await _client.ListCollectionsAsync();

        if (collections.Contains(_options.CollectionName))
        {
            return;
        }

        await _client.CreateCollectionAsync(
            collectionName: _options.CollectionName,
            vectorsConfig: new VectorParams
            {
                Size = (ulong)vectorSize,
                Distance = Distance.Cosine
            });
    }
}