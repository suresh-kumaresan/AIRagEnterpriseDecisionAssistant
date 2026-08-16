namespace AIRagEnterpriseDecisionAssistant.Infrastructure.VectorStore;

public sealed class QdrantOptions
{
    public string Host { get; set; } = string.Empty;

    public int Port { get; set; } = 6334;

    public bool Https { get; set; } = true;

    public string ApiKey { get; set; } = string.Empty;

    public string CollectionName { get; set; } = "enterprise_document_chunks";
}