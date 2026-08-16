namespace AIRagEnterpriseDecisionAssistant.Domain.Entities;

public sealed class RetrievedContext
{
    public Guid DocumentId { get; init; }

    public Guid ChunkId { get; init; }

    public string Content { get; init; } = string.Empty;

    public string SourceReference { get; init; } = string.Empty;

    public double SimilarityScore { get; init; }
}