using System.Text.Json.Serialization;

namespace AIRagEnterpriseDecisionAssistant.Infrastructure.AI.Models;

public sealed class OllamaEmbeddingResponse
{
    public float[][] Embeddings { get; set; } = [];
}