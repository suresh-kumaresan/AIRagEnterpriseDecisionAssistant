namespace AIRagEnterpriseDecisionAssistant.Application.DTOs.Documents;

public sealed class UploadDocumentResponse
{
    public Guid DocumentId { get; init; }

    public string FileName { get; init; } = string.Empty;

    public int ChunkCount { get; init; }

    public string Message { get; init; } = string.Empty;
}