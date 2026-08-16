namespace AIRagEnterpriseDecisionAssistant.Domain.Entities;

public sealed class Document
{
    public Guid Id { get; init; }

    public string FileName { get; init; } = string.Empty;

    public string FilePath { get; init; } = string.Empty;

    public string ContentType { get; init; } = string.Empty;

    public long FileSize { get; init; }

    public DateTime UploadedAtUtc { get; init; }

    public List<DocumentChunk> Chunks { get; init; } = [];
}