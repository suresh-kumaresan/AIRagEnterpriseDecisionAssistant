namespace AIRagEnterpriseDecisionAssistant.Domain.Entities;

public sealed class DocumentChunk
{
    public Guid Id { get; init; }

    public Guid DocumentId { get; init; }

    public int ChunkIndex { get; init; }

    public string Content { get; init; } = string.Empty;

    public string SourceReference { get; init; } = string.Empty;

    public int TokenCount { get; init; }

    public float[] Embedding { get; init; } = [];
}