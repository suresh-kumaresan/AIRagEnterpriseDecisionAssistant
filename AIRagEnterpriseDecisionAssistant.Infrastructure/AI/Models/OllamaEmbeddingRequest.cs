namespace AIRagEnterpriseDecisionAssistant.Infrastructure.AI.Models;

public sealed class OllamaEmbeddingRequest
{
    public string Model { get; set; } = string.Empty;

    public string Input { get; set; } = string.Empty;
}